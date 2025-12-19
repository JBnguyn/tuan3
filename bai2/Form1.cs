using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace bai2
{
    public partial class Form1 : Form
    {
        private string currentFileName = "";
        private bool isNewDocument = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFonts();
            LoadSizes();
            SetDefaultFont();
        }

        private void LoadFonts()
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                cmbFont.Items.Add(font.Name);
            }
        }

        private void LoadSizes()
        {
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cmbSize.Items.Add(size.ToString());
            }
        }

        private void SetDefaultFont()
        {
            cmbFont.Text = "Tahoma";
            cmbSize.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void NewDocument_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            SetDefaultFont();
            currentFileName = "";
            isNewDocument = true;
            this.Text = "Soạn thảo văn bản";
        }

        private void OpenFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Text files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string extension = Path.GetExtension(openFileDialog1.FileName).ToLower();
                    if (extension == ".rtf")
                    {
                        richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
                    }
                    else if (extension == ".txt")
                    {
                        richTextBox1.Text = File.ReadAllText(openFileDialog1.FileName);
                        richTextBox1.SelectAll();
                        richTextBox1.SelectionFont = new Font("Tahoma", 14);
                        richTextBox1.Select(0, 0);
                    }
                    else
                    {
                        richTextBox1.Text = File.ReadAllText(openFileDialog1.FileName);
                    }
                    currentFileName = openFileDialog1.FileName;
                    isNewDocument = false;
                    this.Text = "Soạn thảo văn bản - " + Path.GetFileName(currentFileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi mở tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFile_Click(object sender, EventArgs e)
        {
            if (isNewDocument || string.IsNullOrEmpty(currentFileName))
            {
                saveFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf|Text files (*.txt)|*.txt";
                saveFileDialog1.DefaultExt = "rtf";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        SaveFileByExtension(saveFileDialog1.FileName);
                        currentFileName = saveFileDialog1.FileName;
                        isNewDocument = false;
                        this.Text = "Soạn thảo văn bản - " + Path.GetFileName(currentFileName);
                        MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    SaveFileByExtension(currentFileName);
                    MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFileByExtension(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLower();
            if (extension == ".txt")
            {
                File.WriteAllText(fileName, richTextBox1.Text);
            }
            else
            {
                richTextBox1.SaveFile(fileName, RichTextBoxStreamType.RichText);
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Font_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
            }
        }

        private void FontChanged(object sender, EventArgs e)
        {
            if (cmbFont.SelectedItem != null && cmbSize.SelectedItem != null)
            {
                try
                {
                    string fontName = cmbFont.SelectedItem.ToString();
                    float fontSize = float.Parse(cmbSize.SelectedItem.ToString());
                    
                    Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
                    Font newFont = new Font(fontName, fontSize, currentFont.Style);
                    
                    if (richTextBox1.SelectionLength > 0)
                    {
                        richTextBox1.SelectionFont = newFont;
                    }
                    else
                    {
                        richTextBox1.Font = newFont;
                    }
                }
                catch { }
            }
        }

        private void StyleButton_Click(object sender, EventArgs e)
        {
            ToolStripButton btn = sender as ToolStripButton;
            Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            FontStyle newStyle = currentFont.Style;

            if (btn == btnBold)
            {
                newStyle = btn.Checked ? newStyle | FontStyle.Bold : newStyle & ~FontStyle.Bold;
            }
            else if (btn == btnItalic)
            {
                newStyle = btn.Checked ? newStyle | FontStyle.Italic : newStyle & ~FontStyle.Italic;
            }
            else if (btn == btnUnderline)
            {
                newStyle = btn.Checked ? newStyle | FontStyle.Underline : newStyle & ~FontStyle.Underline;
            }

            Font newFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            
            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.SelectionFont = newFont;
            }
            else
            {
                richTextBox1.Font = newFont;
            }
        }

        private void RichTextBox_SelectionChanged(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
            
            cmbFont.Text = currentFont.FontFamily.Name;
            cmbSize.Text = currentFont.Size.ToString();
            
            btnBold.Checked = currentFont.Bold;
            btnItalic.Checked = currentFont.Italic;
            btnUnderline.Checked = currentFont.Underline;
        }
    }
}
