using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneNewtSemanticSearch
{
    internal class SearchResult
    {
        public string page_id { get; set; }
        public string page_name { get; set; }
        public string page_last_modified { get; set; }
        public string page_rel_path { get; set; }
        public string content_chunk { get; set; }
        public double distance { get; set; }
    }
}
