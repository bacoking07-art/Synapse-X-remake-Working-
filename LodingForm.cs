using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace snapse
{
    public class LoadingForm : Form
    {
        private Panel topPanel;
        private PictureBox logoBox;
        private Label titleLabel;
        private Label statusHeaderLabel;
        private Label statusSubLabel;
        private Panel progressTrack;
        private Panel progressFill;

        public LoadingForm()
        {
            ThemeManager.LoadTheme();

            this.Text = "Synapse X";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(340, 165);
            this.BackColor = ThemeManager.MainBg;

            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = ThemeManager.TopBarBg
            };

            logoBox = new PictureBox
            {
                Location = new Point(6, 2),
                Size = new Size(32, 32),
                BackColor = Color.Transparent
            };
            LoadLogoFromExe(logoBox);

            titleLabel = new Label
            {
                Text = "Synapse X",
                ForeColor = ThemeManager.TextColor,
                Font = new Font("Segoe UI", 9.75F),
                AutoSize = true,
                Location = new Point(135, 9)
            };

            topPanel.Controls.Add(logoBox);
            topPanel.Controls.Add(titleLabel);

            statusHeaderLabel = new Label
            {
                Text = "Status",
                ForeColor = ThemeManager.TextColor,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(340, 20),
                Location = new Point(0, 54)
            };

            statusSubLabel = new Label
            {
                Text = "Checking data...",
                ForeColor = ThemeManager.TextColor,
                Font = new Font("Segoe UI", 9.5F),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(340, 20),
                Location = new Point(0, 76)
            };

            progressTrack = new Panel
            {
                Size = new Size(280, 14),
                Location = new Point(30, 110),
                BackColor = ThemeManager.PanelBg
            };
            RoundControl(progressTrack, 14);

            progressFill = new Panel
            {
                Size = new Size(0, 14),
                Location = new Point(0, 0),
                BackColor = ThemeManager.AccentColor
            };

            progressTrack.Controls.Add(progressFill);
            this.Controls.Add(topPanel);
            this.Controls.Add(statusHeaderLabel);
            this.Controls.Add(statusSubLabel);
            this.Controls.Add(progressTrack);

            this.Load += LoadingForm_Load;
        }


        private void LoadLogoFromExe(PictureBox box)
        {
            try
            {
                using (Icon appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath))
                using (Bitmap orig = appIcon.ToBitmap())
                {
                    Bitmap highQuality = new Bitmap(box.Width, box.Height);
                    using (Graphics g = Graphics.FromImage(highQuality))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.CompositingQuality = CompositingQuality.HighQuality;

                        g.DrawImage(orig, 0, 0, box.Width, box.Height);
                    }

                    box.SizeMode = PictureBoxSizeMode.Normal;
                    box.Image = highQuality;
                }
            }
            catch { }
        }

        private void RoundControl(Control ctrl, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(ctrl.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(ctrl.Width - radius, ctrl.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, ctrl.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            ctrl.Region = new Region(path);
        }

        private async void LoadingForm_Load(object sender, EventArgs e)
        {
            string[] stages = { "Checking data...", "Downloading libraries...", "Initializing UI...", "Ready!" };

            for (int i = 0; i <= 100; i++)
            {
                progressFill.Width = (int)Math.Round(progressTrack.Width * (i / 100.0));
                progressFill.Refresh();

                if (i < 35) statusSubLabel.Text = stages[0];
                else if (i < 70) statusSubLabel.Text = stages[1];
                else if (i < 95) statusSubLabel.Text = stages[2];
                else statusSubLabel.Text = stages[3];

                await Task.Delay(40);
            }

            await Task.Delay(500);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
