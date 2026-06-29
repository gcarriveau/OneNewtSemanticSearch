using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using LinqToOneNote;

namespace OneNewtSemanticSearch
{
    public partial class OneNewt : Form
    {
        private static string nl = "\r\n";
        public static HttpClient httpClient = new HttpClient();
        private static String OLLAMA_URL = "http://localhost:11434/api/embed";
        private static String MODEL = "qwen3-embedding:latest";
        private List<SearchResult> _searchResults = new List<SearchResult>();
        BindingSource bs = new BindingSource();

        public OneNewt()
        {
            InitializeComponent();
        }


        private void OneNewt_Load(object sender, EventArgs e)
        {
            httpClient.BaseAddress = new Uri(uriString: OLLAMA_URL);
            cbMaxResults.SelectedIndex = 0;
            bs.DataSource = _searchResults;
            cbPageNames.DisplayMember = "page_name";
            cbPageNames.DataSource = bs;
            lbPageId.DataBindings.Add("Text", bs, "page_id");
            lbPageRelPath.DataBindings.Add("Text", bs, "page_rel_path");
            lbPageLastModified.DataBindings.Add("Text", bs, "page_last_modified");
            lbDistance.DataBindings.Add("Text", bs, "distance");
            tbChunkInfo.DataBindings.Add("Text", bs, "content_chunk");

        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            _searchResults.Clear();
            string aiResponse = await getEmbeddingVectors(tbSearchText.Text);
            await SearchPages(aiResponse);
            //if (_searchResults.Count > 0)
            //    cbPageNames.SelectedIndex = 0;
            ResetSearchResults();
        }

        internal void ResetSearchResults()
        {
            if (cbPageNames.InvokeRequired)
            {
                cbPageNames.Invoke(new MethodInvoker(ResetBindings));
            }
            else
            {
                bs.ResetBindings(false);
                if (bs.Count > 0)
                    cbPageNames.SelectedIndex = 0;
            }
        }

        internal async Task SearchPages(string content_vector)
        {
            await Task.Run(() =>
            {
                // Get embedding for the text of the query
                using (SQLiteConnection con = new SQLiteConnection("Data Source=OneNoteVectors.db; Mode=ReadWrite"))
                {
                    con.Open();
                    con.EnableExtensions(true);
                    con.LoadExtension("vec0.dll");
                    SQLiteCommand cmd = con.CreateCommand();
                    cmd.CommandText = """
                    select page_id, page_name, page_last_modified, page_rel_path, content_chunk, distance
                    from vec_onenote
                    where content_embedding match @aiResponse
                        and k = @k
                    """;
                    cmd.Parameters.AddWithValue("@aiResponse", content_vector);
                    cmd.Parameters.AddWithValue("@k", DbType.Int32).Value = Int32.Parse(cbMaxResults.Text);

                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            SearchResult sr = new SearchResult();
                            sr.page_id = (string)dr["page_id"];
                            sr.page_name = (string)dr["page_name"];
                            sr.page_last_modified = (string)dr["page_last_modified"];
                            sr.page_rel_path = (string)dr["page_rel_path"];
                            sr.content_chunk = (string)dr["content_chunk"];
                            sr.distance = (double)dr["distance"];
                            _searchResults.Add(sr);
                        }
                        dr.Close();
                    }
                    con.Close();
                }
            });
        }

        internal async Task<string> getEmbeddingVectors(string text)
        {
            JsonObject requestBody = new JsonObject();
            requestBody.Add("model", MODEL);
            requestBody.Add("input", text);
            requestBody.Add("stream", false);
            JsonObject? jsonResponse = null;
            try
            {
                HttpResponseMessage? response = await httpClient.PostAsJsonAsync("", requestBody);
                response.EnsureSuccessStatusCode();
                jsonResponse = await response.Content.ReadFromJsonAsync<JsonObject>();
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                return "";
            }
            catch (JsonException ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                return "";
            }
            if (jsonResponse == null)
            {
                Debug.WriteLine($"Error: AI returned null.");
                return "Error: null response.";
            }
            JsonNode? jn;
            bool success = jsonResponse.TryGetPropertyValue("embeddings", out jn);
            return jn == null ? "[]" : jn[0].ToJsonString();
        }

        private void btnOpenPage_Click(object sender, EventArgs e)
        {
            SearchResult? sr = cbPageNames.SelectedItem as SearchResult;
            if (sr == null) return;
            btnOpenPage.Enabled = false;
            NavItem n = new NavItem(sr.page_id);
            OneNote.Open(n);
            btnOpenPage.Enabled = true;
        }

        private void btnDeleteChunk_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection con = new SQLiteConnection("Data Source=OneNoteVectors.db ; Mode=ReadWrite"))
            {
                con.Open();
                con.EnableExtensions(true);
                con.LoadExtension("vec0.dll");
                SQLiteCommand cmd = con.CreateCommand();
                cmd.CommandText = """
                    delete from vec_onenote where page_id = @page_id
                    """;
                cmd.Parameters.Add("@page_id", DbType.String).Value = lbPageId.Text;
                cmd.ExecuteNonQuery();
                _searchResults.RemoveAt(cbPageNames.SelectedIndex);
                bs.ResetBindings(false);
                if (_searchResults.Count != 0)
                    cbPageNames.SelectedIndex = 0;
            }
        }

        private void btnMetaDataSearch_Click(object sender, EventArgs e)
        {
            // clear the search results...
            _searchResults.Clear();

            // extract quoted strings
            string[] searchStringParts = tbSearchText.Text.Trim().Split(' ');
            List<string> fullParts = new List<string>();
            string tempPart = "";
            foreach (string stringPart in searchStringParts)
            {
                if (stringPart.StartsWith("\"") && !stringPart.EndsWith("\""))
                    tempPart += stringPart.Substring(1);
                else if (stringPart.StartsWith("\"") && stringPart.EndsWith("\"") && stringPart.Length > 2)
                    fullParts.Add(stringPart.Substring(1, stringPart.Length - 2));
                else if (stringPart.EndsWith("\""))
                {
                    tempPart += " " + stringPart.Substring(0, stringPart.Length - 1);
                    fullParts.Add(tempPart);
                    tempPart = "";
                }
                else if (stringPart.Length > 0 && tempPart.Length == 0)
                    fullParts.Add(stringPart);
                else if (tempPart.Length > 0)
                    tempPart += " " + stringPart;
            }
            if (fullParts.Count == 0) return;
            StringBuilder queryText = new StringBuilder("""
                select page_id, page_name, page_last_modified, page_rel_path, content_chunk
                from vec_onenote
                where 1 = 0

                """);
            for (int i = 0; i < fullParts.Count; i++)
            {
                tempPart = fullParts[i].Replace("'", "");
                queryText.AppendLine("or page_name like '%" + tempPart + "%'");
                queryText.AppendLine("or page_name like '%" + tempPart + "%'");
                queryText.AppendLine("or content_chunk like '%" + tempPart + "%'");
            }
            queryText.AppendLine("limit " + cbMaxResults.Text);

            // Debug - display the query in tbChunkInfo textbox
            //tbChunkInfo.Clear();
            //tbChunkInfo.Text = queryText.ToString();
            using (SQLiteConnection con = new SQLiteConnection("Data Source=OneNoteVectors.db; Mode=ReadWrite"))
            {
                con.Open();
                con.EnableExtensions(true);
                con.LoadExtension("vec0.dll");
                SQLiteCommand cmd = con.CreateCommand();
                cmd.CommandText = queryText.ToString();

                using (SQLiteDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        SearchResult sr = new SearchResult();
                        sr.page_id = (string)dr["page_id"];
                        sr.page_name = (string)dr["page_name"];
                        sr.page_last_modified = (string)dr["page_last_modified"];
                        sr.page_rel_path = (string)dr["page_rel_path"];
                        sr.content_chunk = (string)dr["content_chunk"];
                        sr.distance = 1;
                        _searchResults.Add(sr);
                    }
                    dr.Close();
                }
                con.Close();
            }
            ResetSearchResults();
        }
    }
}
