using System.Diagnostics;
using System.IO;

namespace downloader
{
    public partial class Video : Form
    {
        public Video()
        {
            InitializeComponent();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }


       private void button1_Click(object sender, EventArgs e)
        {
            string url = textBox1.Text;
            string quality = comboBox1.SelectedItem.ToString();
            string location = textBox2.Text;

            if (string.IsNullOrWhiteSpace(url))

            {
                MessageBox.Show("Please enter a URL");
                return;
            }
            else if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please enter a quality");
                return;
            }
            else if (string.IsNullOrWhiteSpace(location))
            {
                MessageBox.Show("Please enter a location");
                return;
            }


            string format = "";

            if (quality == "Best")
            {
                format = "best";
            }
            else if (quality == "720p")
            {
                format = "bestvideo[height<=720]+bestaudio/best[height<=720]";
            }
            else if (quality == "480p")
            {
                format = "bestvideo[height<=480]+bestaudio/best[height<=480]";
            }



            string arguments = $"-f \"{format}\" -o \"{location}\\%(title)s.%(ext)s\" --newline {url}";


            string ytdlpPath = Path.Combine(Application.StartupPath, "yt-dlp.exe");
            if (!File.Exists(ytdlpPath))
            {
                MessageBox.Show("yt-dlp.exe not found!");
                return;
            }

            ProcessStartInfo psi = new ProcessStartInfo()
            {
                FileName = ytdlpPath,
                Arguments = arguments,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                progressBar1.Value = 0;

                Process process = new Process();
                process.StartInfo = psi;
                process.EnableRaisingEvents = true;


                process.OutputDataReceived += (sender, e2) =>
                {
                    if (!string.IsNullOrEmpty(e2.Data))
                    {
                        string line = e2.Data;

                        if (line.Contains("%"))
                        {
                            try
                            {
                                int percentIndex = line.IndexOf('%');
                                int start = line.LastIndexOf(' ', percentIndex - 1);

                                string percentText = line.Substring(start, percentIndex - start).Trim();
                                percentText = percentText.Replace("%", "");

                                if (double.TryParse(percentText, out double percent))
                                {
                                    int value = (int)percent;

                                    Invoke(new Action(() =>
                                    {
                                        progressBar1.Value = Math.Min(100, Math.Max(0, value));
                                        label4.Text = value + "%";
                                    }));
                                }
                            }
                            catch { }
                        }
                    }
                };

                process.Exited += (sender, e2) =>
                {
                    Invoke(new Action(() =>
                    {
                        progressBar1.Value = 100;
                        label4.Text = "100%";
                        MessageBox.Show("Download Completed!");

                        Task.Delay(2000).ContinueWith(_ =>
                        {
                            Invoke(new Action(() =>
                            {
                                progressBar1.Value = 0;
                                label4.Text = "0%";
                            }));
                        });

                    }));
                };

                process.Start();
                process.BeginOutputReadLine();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }












        private void button2_Click(object sender, EventArgs e)
        {


            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select Download Folder";
                folderDialog.ShowNewFolderButton = true;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    textBox2.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }


}
