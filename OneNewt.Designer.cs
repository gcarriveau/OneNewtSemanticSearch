namespace OneNewtSemanticSearch
{
    partial class OneNewt
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OneNewt));
            btnSearch = new Button();
            tbSearchText = new TextBox();
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            btnOpenPage = new Button();
            cbMaxResults = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            cbPageNames = new ComboBox();
            tbChunkInfo = new TextBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            btnDeleteChunk = new Button();
            lbDistance = new Label();
            label8 = new Label();
            lbPageId = new Label();
            label7 = new Label();
            lbPageLastModified = new Label();
            label6 = new Label();
            lbPageRelPath = new Label();
            label5 = new Label();
            label4 = new Label();
            btnMetaDataSearch = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(631, 34);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 40);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "Semantic Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // tbSearchText
            // 
            tbSearchText.Location = new Point(13, 35);
            tbSearchText.Multiline = true;
            tbSearchText.Name = "tbSearchText";
            tbSearchText.ScrollBars = ScrollBars.Vertical;
            tbSearchText.Size = new Size(612, 39);
            tbSearchText.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(btnOpenPage);
            groupBox1.Controls.Add(cbMaxResults);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cbPageNames);
            groupBox1.Location = new Point(13, 81);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 149);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Results";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(274, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(496, 91);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnOpenPage
            // 
            btnOpenPage.Location = new Point(676, 21);
            btnOpenPage.Name = "btnOpenPage";
            btnOpenPage.Size = new Size(94, 23);
            btnOpenPage.TabIndex = 4;
            btnOpenPage.Text = "OPEN";
            btnOpenPage.UseVisualStyleBackColor = true;
            btnOpenPage.Click += btnOpenPage_Click;
            // 
            // cbMaxResults
            // 
            cbMaxResults.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaxResults.FormattingEnabled = true;
            cbMaxResults.Items.AddRange(new object[] { "3", "5", "10", "15", "20", "30", "50", "75", "100" });
            cbMaxResults.Location = new Point(139, 50);
            cbMaxResults.Name = "cbMaxResults";
            cbMaxResults.Size = new Size(53, 23);
            cbMaxResults.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 53);
            label2.Name = "label2";
            label2.Size = new Size(127, 15);
            label2.TabIndex = 2;
            label2.Text = "Max Results to Display:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 25);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 1;
            label1.Text = "Page:";
            // 
            // cbPageNames
            // 
            cbPageNames.FormattingEnabled = true;
            cbPageNames.Location = new Point(48, 21);
            cbPageNames.Name = "cbPageNames";
            cbPageNames.Size = new Size(622, 23);
            cbPageNames.TabIndex = 0;
            // 
            // tbChunkInfo
            // 
            tbChunkInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbChunkInfo.Location = new Point(7, 160);
            tbChunkInfo.Multiline = true;
            tbChunkInfo.Name = "tbChunkInfo";
            tbChunkInfo.ReadOnly = true;
            tbChunkInfo.ScrollBars = ScrollBars.Vertical;
            tbChunkInfo.Size = new Size(764, 207);
            tbChunkInfo.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 17);
            label3.Name = "label3";
            label3.Size = new Size(209, 15);
            label3.TabIndex = 3;
            label3.Text = "What are you looking for in OneNewt?";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(btnDeleteChunk);
            groupBox2.Controls.Add(lbDistance);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(lbPageId);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(lbPageLastModified);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(lbPageRelPath);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(tbChunkInfo);
            groupBox2.Location = new Point(12, 236);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(777, 373);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Newt Doots";
            // 
            // btnDeleteChunk
            // 
            btnDeleteChunk.Location = new Point(621, 131);
            btnDeleteChunk.Name = "btnDeleteChunk";
            btnDeleteChunk.Size = new Size(150, 23);
            btnDeleteChunk.TabIndex = 15;
            btnDeleteChunk.Text = "DELETE THIS CHUNK";
            btnDeleteChunk.UseVisualStyleBackColor = true;
            btnDeleteChunk.Click += btnDeleteChunk_Click;
            // 
            // lbDistance
            // 
            lbDistance.AutoSize = true;
            lbDistance.Location = new Point(126, 111);
            lbDistance.Name = "lbDistance";
            lbDistance.Size = new Size(10, 15);
            lbDistance.TabIndex = 14;
            lbDistance.Text = ".";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(7, 111);
            label8.Name = "label8";
            label8.Size = new Size(107, 15);
            label8.TabIndex = 13;
            label8.Text = "Semantic Distance:";
            // 
            // lbPageId
            // 
            lbPageId.AutoSize = true;
            lbPageId.Location = new Point(126, 85);
            lbPageId.Name = "lbPageId";
            lbPageId.Size = new Size(10, 15);
            lbPageId.TabIndex = 12;
            lbPageId.Text = ".";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(7, 85);
            label7.Name = "label7";
            label7.Size = new Size(49, 15);
            label7.TabIndex = 11;
            label7.Text = "Page Id:";
            // 
            // lbPageLastModified
            // 
            lbPageLastModified.AutoSize = true;
            lbPageLastModified.Location = new Point(126, 56);
            lbPageLastModified.Name = "lbPageLastModified";
            lbPageLastModified.Size = new Size(10, 15);
            lbPageLastModified.TabIndex = 10;
            lbPageLastModified.Text = ".";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(7, 56);
            label6.Name = "label6";
            label6.Size = new Size(82, 15);
            label6.TabIndex = 9;
            label6.Text = "Last Modified:";
            // 
            // lbPageRelPath
            // 
            lbPageRelPath.AutoSize = true;
            lbPageRelPath.Location = new Point(126, 28);
            lbPageRelPath.Name = "lbPageRelPath";
            lbPageRelPath.Size = new Size(10, 15);
            lbPageRelPath.TabIndex = 8;
            lbPageRelPath.Text = ".";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 142);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 7;
            label5.Text = "Exerpt:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 28);
            label4.Name = "label4";
            label4.Size = new Size(85, 15);
            label4.TabIndex = 6;
            label4.Text = "Page Location:";
            // 
            // btnMetaDataSearch
            // 
            btnMetaDataSearch.Location = new Point(712, 35);
            btnMetaDataSearch.Name = "btnMetaDataSearch";
            btnMetaDataSearch.Size = new Size(76, 39);
            btnMetaDataSearch.TabIndex = 8;
            btnMetaDataSearch.Text = "Metadata Search";
            btnMetaDataSearch.UseVisualStyleBackColor = true;
            btnMetaDataSearch.Click += btnMetaDataSearch_Click;
            // 
            // OneNewt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 621);
            Controls.Add(btnMetaDataSearch);
            Controls.Add(groupBox2);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(tbSearchText);
            Controls.Add(btnSearch);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "OneNewt";
            Text = "OneNewt Semantic Search";
            Load += OneNewt_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSearch;
        private TextBox tbSearchText;
        private GroupBox groupBox1;
        private ComboBox cbPageNames;
        private TextBox tbChunkInfo;
        private Button btnOpenPage;
        private ComboBox cbMaxResults;
        private Label label2;
        private Label label1;
        private Label label3;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private Label label5;
        private Label label4;
        private Label lbPageLastModified;
        private Label label6;
        private Label lbPageRelPath;
        private Label lbPageId;
        private Label label7;
        private Label label8;
        private Label lbDistance;
        private Button btnDeleteChunk;
        private Button btnMetaDataSearch;
    }
}
