using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateTimeStatus();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Media files (*.mp4;*.avi;*.wmv;*.mp3;*.wav;*.mkv)|*.mp4;*.avi;*.wmv;*.mp3;*.wav;*.mkv|All files (*.*)|*.*";
                openFileDialog.Title = "Select Media File";
                
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    axWindowsMediaPlayer1.URL = openFileDialog.FileName;
                    timeStatusLabel.Text = $"Loaded: {System.IO.Path.GetFileName(openFileDialog.FileName)} | {DateTime.Now:HH:mm:ss}";
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateTimeStatus();
        }

        private void UpdateTimeStatus()
        {
            timeStatusLabel.Text = $"Hôm nay là ngày {DateTime.Now:dd/MM/yyyy} - Bây giờ là {DateTime.Now:HH:mm:ss}";
        }
    }
}
