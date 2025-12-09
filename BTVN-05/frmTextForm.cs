using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace BTVN_05
{
    public partial class frmTextForm : Form
    {
        private string currentFilePath = "";

        public frmTextForm()
        {
            InitializeComponent();
            richText.TextChanged += RichText_TextChanged;
        }
        private void frmTextForm_Load(object sender, EventArgs e)
        {
            foreach (System.Drawing.FontFamily font in new InstalledFontCollection().Families)
            {
                tcmbFont.Items.Add(font.Name);
            }
            menuNew.ShortcutKeys = Keys.Control | Keys.N;            // Ctrl + N
            menuOpen.ShortcutKeys = Keys.Control | Keys.O;           // Ctrl + O
            menuSave.ShortcutKeys = Keys.Control | Keys.S;           // Ctrl + S
            menuExit.ShortcutKeys = Keys.Alt | Keys.F4;              // Alt + F4

            menuNew.ShowShortcutKeys = true;
            menuOpen.ShowShortcutKeys = true;

            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                tcmbSize.Items.Add(size.ToString());
            }

            tcmbFont.SelectedItem = "Tahoma";
            tcmbSize.SelectedItem = "14";
            richText.Font = new Font("Tahoma", 14);

            UpdateWordCount();
        }

        private void menuNew_Click(object sender, EventArgs e)
        {
            richText.Clear();
            tcmbFont.SelectedItem = "Tahoma";
            tcmbSize.SelectedItem = "14";
            richText.Font = new Font("Tahoma", 14);

            currentFilePath = "";
            this.Text = "Soạn thảo văn bản";
            UpdateWordCount();
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (Path.GetExtension(openDlg.FileName).ToLower() == ".rtf")
                    {
                        richText.LoadFile(openDlg.FileName, RichTextBoxStreamType.RichText);
                    }
                    else 
                    {
                        richText.LoadFile(openDlg.FileName, RichTextBoxStreamType.PlainText);
                    }

                    currentFilePath = openDlg.FileName;
                    this.Text = "Soạn thảo văn bản - " + Path.GetFileName(currentFilePath);
                    UpdateWordCount();
                }                
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể mở tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveDlg = new SaveFileDialog();
                saveDlg.Filter = "Rich Text Format (*.rtf)|*.rtf";

                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        richText.SaveFile(saveDlg.FileName, RichTextBoxStreamType.RichText);
                        currentFilePath = saveDlg.FileName;
                        this.Text = "Soạn thảo văn bản - " + Path.GetFileName(currentFilePath);
                        MessageBox.Show("Đã lưu văn bản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                try
                {
                    richText.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Đã lưu văn bản thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuFormat_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            fontDlg.Font = richText.SelectionFont;
            fontDlg.Color = richText.SelectionColor;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                // Áp dụng định dạng cho vùng văn bản đang được chọn
                richText.SelectionColor = fontDlg.Color;
                richText.SelectionFont = fontDlg.Font;
            }
        }

        private void tcmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFormatFromToolStrip();
        }

        private void tcmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFormatFromToolStrip();
        }

        private void ApplyFormatFromToolStrip()
        {
            if (tcmbFont.SelectedItem != null && tcmbSize.SelectedItem != null)
            {
                string newFontName = tcmbFont.SelectedItem.ToString();
                float newSize = float.Parse(tcmbSize.SelectedItem.ToString());

                FontStyle currentStyle = FontStyle.Regular;
                if (richText.SelectionFont != null)
                {
                    currentStyle = richText.SelectionFont.Style;
                }

                richText.SelectionFont = new Font(newFontName, newSize, currentStyle);

            }
        }

        private void ToggleStyle(ToolStripButton button, FontStyle style)
        {
            if (richText.SelectionFont == null) return;

            Font currentFont = richText.SelectionFont;
            FontStyle newStyle = currentFont.Style;

            if (currentFont.Style.HasFlag(style))
            {
                newStyle &= ~style;
                button.Checked = false;
            }
            else
            {
                newStyle |= style;
                button.Checked = true;
            }

            richText.SelectionFont = new Font(currentFont, newStyle);
        }

        private void tbtnBold_Click(object sender, EventArgs e)
        {
            ToggleStyle(tbtnBold, FontStyle.Bold);
        }

        private void tbtnItalic_Click(object sender, EventArgs e)
        {
            ToggleStyle(tbtnItalic, FontStyle.Italic);
        }

        private void tbtnUnderline_Click(object sender, EventArgs e)
        {
            ToggleStyle(tbtnUnderline, FontStyle.Underline);
        }

        private void RichText_TextChanged(object sender, EventArgs e)
        {
            UpdateWordCount();
        }

        private void UpdateWordCount()
        {
            string text = richText.Text;
            string cleanedText = text.Trim();

            int wordCount = 0;
            if (!string.IsNullOrEmpty(cleanedText))
            {
                wordCount = cleanedText.Split(new char[] { ' ', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            }

            statusWordCount.Text = "Tổng số từ: " + wordCount.ToString();
        }
    }
}