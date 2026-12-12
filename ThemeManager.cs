using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace snapse
{
    public static class ThemeManager
    {
        public static Color MainBg = Color.FromArgb(30, 30, 30);
        public static Color TopBarBg = Color.FromArgb(20, 20, 20);
        public static Color PanelBg = Color.FromArgb(50, 50, 50);
        public static Color ButtonBg = Color.FromArgb(60, 60, 60);
        public static Color AccentColor = Color.FromArgb(65, 0, 195);
        public static Color TextColor = Color.FromArgb(240, 240, 240);

        private static string ConfigPath
        {
            get { return Path.Combine(Application.StartupPath, "theme.cfg"); }
        }

        public static void LoadTheme()
        {
            try
            {
                if (!File.Exists(ConfigPath)) return;
                string[] lines = File.ReadAllLines(ConfigPath);
                if (lines.Length >= 6)
                {
                    MainBg = Color.FromArgb(int.Parse(lines[0]));
                    TopBarBg = Color.FromArgb(int.Parse(lines[1]));
                    PanelBg = Color.FromArgb(int.Parse(lines[2]));
                    ButtonBg = Color.FromArgb(int.Parse(lines[3]));
                    AccentColor = Color.FromArgb(int.Parse(lines[4]));
                    TextColor = Color.FromArgb(int.Parse(lines[5]));
                }
            }
            catch { }
        }

        public static void SaveTheme()
        {
            try
            {
                string[] lines = new string[]
                {
                    MainBg.ToArgb().ToString(),
                    TopBarBg.ToArgb().ToString(),
                    PanelBg.ToArgb().ToString(),
                    ButtonBg.ToArgb().ToString(),
                    AccentColor.ToArgb().ToString(),
                    TextColor.ToArgb().ToString()
                };
                File.WriteAllLines(ConfigPath, lines);
            }
            catch { }
        }

        public static void ResetToDefault()
        {
            MainBg = Color.FromArgb(30, 30, 30);
            TopBarBg = Color.FromArgb(20, 20, 20);
            PanelBg = Color.FromArgb(50, 50, 50);
            ButtonBg = Color.FromArgb(60, 60, 60);
            AccentColor = Color.FromArgb(65, 0, 195);
            TextColor = Color.FromArgb(240, 240, 240);
            SaveTheme();
        }
    }
}
