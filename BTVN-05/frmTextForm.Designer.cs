namespace BTVN_05
{
    partial class frmTextForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTextForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNew = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFormat = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tbtnNew = new System.Windows.Forms.ToolStripButton();
            this.tbtnOpen = new System.Windows.Forms.ToolStripButton();
            this.tbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tcmbFont = new System.Windows.Forms.ToolStripComboBox();
            this.tcmbSize = new System.Windows.Forms.ToolStripComboBox();
            this.tbtnBold = new System.Windows.Forms.ToolStripButton();
            this.tbtnItalic = new System.Windows.Forms.ToolStripButton();
            this.tbtnUnderline = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusWordCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.richText = new System.Windows.Forms.RichTextBox();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.menuFormat});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuNew,
            this.menuOpen,
            this.menuSave,
            this.menuExit});
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(85, 24);
            this.hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // menuNew
            // 
            this.menuNew.Image = global::BTVN_05.Properties.Resources.newFile;
            this.menuNew.Name = "menuNew";
            this.menuNew.Size = new System.Drawing.Size(224, 26);
            this.menuNew.Text = "Tạo văn bản mới";
            this.menuNew.Click += new System.EventHandler(this.menuNew_Click);
            // 
            // menuOpen
            // 
            this.menuOpen.Image = global::BTVN_05.Properties.Resources.openFile;
            this.menuOpen.Name = "menuOpen";
            this.menuOpen.Size = new System.Drawing.Size(224, 26);
            this.menuOpen.Text = "Mở thư mục";
            this.menuOpen.Click += new System.EventHandler(this.menuOpen_Click);
            // 
            // menuSave
            // 
            this.menuSave.Image = global::BTVN_05.Properties.Resources.saveFile;
            this.menuSave.Name = "menuSave";
            this.menuSave.Size = new System.Drawing.Size(224, 26);
            this.menuSave.Text = "Lưu văn bản";
            this.menuSave.Click += new System.EventHandler(this.menuSave_Click);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(224, 26);
            this.menuExit.Text = "Thoát";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // menuFormat
            // 
            this.menuFormat.Name = "menuFormat";
            this.menuFormat.Size = new System.Drawing.Size(92, 24);
            this.menuFormat.Text = "Định dạng";
            this.menuFormat.Click += new System.EventHandler(this.menuFormat_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tbtnNew,
            this.tbtnOpen,
            this.tbtnSave,
            this.tcmbFont,
            this.tcmbSize,
            this.tbtnBold,
            this.tbtnItalic,
            this.tbtnUnderline});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 28);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tbtnNew
            // 
            this.tbtnNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tbtnNew.Image = ((System.Drawing.Image)(resources.GetObject("tbtnNew.Image")));
            this.tbtnNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tbtnNew.Name = "tbtnNew";
            this.tbtnNew.Size = new System.Drawing.Size(29, 25);
            this.tbtnNew.Text = "toolStripButton1";
            this.tbtnNew.Click += new System.EventHandler(this.menuNew_Click);
            // 
            // tbtnOpen
            // 
            this.tbtnOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tbtnOpen.Image = ((System.Drawing.Image)(resources.GetObject("tbtnOpen.Image")));
            this.tbtnOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tbtnOpen.Name = "tbtnOpen";
            this.tbtnOpen.Size = new System.Drawing.Size(29, 25);
            this.tbtnOpen.Text = "toolStripButton2";
            this.tbtnOpen.Click += new System.EventHandler(this.menuOpen_Click);
            // 
            // tbtnSave
            // 
            this.tbtnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tbtnSave.Image = ((System.Drawing.Image)(resources.GetObject("tbtnSave.Image")));
            this.tbtnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tbtnSave.Name = "tbtnSave";
            this.tbtnSave.Size = new System.Drawing.Size(29, 25);
            this.tbtnSave.Text = "toolStripButton3";
            this.tbtnSave.Click += new System.EventHandler(this.menuSave_Click);
            // 
            // tcmbFont
            // 
            this.tcmbFont.Name = "tcmbFont";
            this.tcmbFont.Size = new System.Drawing.Size(121, 28);
            this.tcmbFont.SelectedIndexChanged += new System.EventHandler(this.tcmbFonts_SelectedIndexChanged);
            // 
            // tcmbSize
            // 
            this.tcmbSize.Name = "tcmbSize";
            this.tcmbSize.Size = new System.Drawing.Size(121, 28);
            this.tcmbSize.SelectedIndexChanged += new System.EventHandler(this.tcmbSize_SelectedIndexChanged);
            // 
            // tbtnBold
            // 
            this.tbtnBold.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tbtnBold.Image = ((System.Drawing.Image)(resources.GetObject("tbtnBold.Image")));
            this.tbtnBold.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tbtnBold.Name = "tbtnBold";
            this.tbtnBold.Size = new System.Drawing.Size(29, 25);
            this.tbtnBold.Text = "toolStripButton4";
            this.tbtnBold.Click += new System.EventHandler(this.tbtnBold_Click);
            // 
            // tbtnItalic
            // 
            this.tbtnItalic.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tbtnItalic.Image = ((System.Drawing.Image)(resources.GetObject("tbtnItalic.Image")));
            this.tbtnItalic.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tbtnItalic.Name = "tbtnItalic";
            this.tbtnItalic.Size = new System.Drawing.Size(29, 25);
            this.tbtnItalic.Text = "toolStripButton5";
            this.tbtnItalic.Click += new System.EventHandler(this.tbtnItalic_Click);
            // 
            // tbtnUnderline
            // 
            this.tbtnUnderline.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tbtnUnderline.Image = ((System.Drawing.Image)(resources.GetObject("tbtnUnderline.Image")));
            this.tbtnUnderline.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tbtnUnderline.Name = "tbtnUnderline";
            this.tbtnUnderline.Size = new System.Drawing.Size(29, 25);
            this.tbtnUnderline.Text = "toolStripButton6";
            this.tbtnUnderline.Click += new System.EventHandler(this.tbtnUnderline_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusWordCount});
            this.statusStrip1.Location = new System.Drawing.Point(0, 424);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 26);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // statusWordCount
            // 
            this.statusWordCount.Name = "statusWordCount";
            this.statusWordCount.Size = new System.Drawing.Size(120, 20);
            this.statusWordCount.Text = "Tổng số trang : 0";
            // 
            // richText
            // 
            this.richText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richText.Location = new System.Drawing.Point(0, 56);
            this.richText.Name = "richText";
            this.richText.Size = new System.Drawing.Size(800, 368);
            this.richText.TabIndex = 4;
            this.richText.Text = "";
            this.richText.TextChanged += new System.EventHandler(this.RichText_TextChanged);
            // 
            // frmTextForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.richText);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmTextForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soạn thảo văn bản";
            this.Load += new System.EventHandler(this.frmTextForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuNew;
        private System.Windows.Forms.ToolStripMenuItem menuFormat;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tbtnNew;
        private System.Windows.Forms.ToolStripButton tbtnOpen;
        private System.Windows.Forms.ToolStripButton tbtnSave;
        private System.Windows.Forms.ToolStripComboBox tcmbFont;
        private System.Windows.Forms.ToolStripComboBox tcmbSize;
        private System.Windows.Forms.ToolStripButton tbtnBold;
        private System.Windows.Forms.ToolStripButton tbtnItalic;
        private System.Windows.Forms.ToolStripButton tbtnUnderline;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusWordCount;
        private System.Windows.Forms.RichTextBox richText;
        private System.Windows.Forms.ToolStripMenuItem menuOpen;
        private System.Windows.Forms.ToolStripMenuItem menuSave;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
    }
}

