using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace snapse
{
    public sealed class ThemeData
    {
        public string Name { get; set; }
        public int MainBg { get; set; }
        public int TopBarBg { get; set; }
        public int PanelBg { get; set; }
        public int ButtonBg { get; set; }
        public int AccentColor { get; set; }
        public int TextColor { get; set; }
    }

    public static class ThemeManager
    {
        public static Color MainBg = Color.FromArgb(30, 30, 30);
        public static Color TopBarBg = Color.FromArgb(20, 20, 20);
        public static Color PanelBg = Color.FromArgb(50, 50, 50);
        public static Color ButtonBg = Color.FromArgb(60, 60, 60);
        public static Color AccentColor = Color.FromArgb(65, 0, 195);
        public static Color TextColor = Color.FromArgb(240, 240, 240);
        public static string ActiveThemeName = "Dark";

        public static readonly string[] PresetNames =
        {
            "Dark", "Midnight", "Crimson", "Dracula", "Nord", "Custom"
        };

        private static string ConfigPath
        {
            get { return Path.Combine(Application.StartupPath, "theme.json"); }
        }

        private static string LegacyConfigPath
        {
            get { return Path.Combine(Application.StartupPath, "theme.cfg"); }
        }

        public static void ApplyPreset(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Equals("Custom", StringComparison.OrdinalIgnoreCase))
            {
                ActiveThemeName = "Custom";
                return;
            }

            switch (name.Trim().ToLowerInvariant())
            {
                case "dark":
                    SetColors(Color.FromArgb(30, 30, 30), Color.FromArgb(20, 20, 20),
                        Color.FromArgb(50, 50, 50), Color.FromArgb(60, 60, 60),
                        Color.FromArgb(65, 0, 195), Color.FromArgb(240, 240, 240));
                    ActiveThemeName = "Dark";
                    break;
                case "midnight":
                    SetColors(Color.FromArgb(17, 24, 39), Color.FromArgb(11, 16, 29),
                        Color.FromArgb(27, 38, 59), Color.FromArgb(38, 52, 77),
                        Color.FromArgb(76, 125, 220), Color.FromArgb(226, 232, 240));
                    ActiveThemeName = "Midnight";
                    break;
                case "crimson":
                    SetColors(Color.FromArgb(28, 18, 22), Color.FromArgb(18, 10, 14),
                        Color.FromArgb(49, 29, 36), Color.FromArgb(68, 37, 47),
                        Color.FromArgb(220, 53, 86), Color.FromArgb(248, 232, 236));
                    ActiveThemeName = "Crimson";
                    break;
                case "dracula":
                    SetColors(Color.FromArgb(40, 42, 54), Color.FromArgb(33, 34, 44),
                        Color.FromArgb(52, 55, 70), Color.FromArgb(68, 71, 90),
                        Color.FromArgb(189, 147, 249), Color.FromArgb(248, 248, 242));
                    ActiveThemeName = "Dracula";
                    break;
                case "nord":
                    SetColors(Color.FromArgb(46, 52, 64), Color.FromArgb(39, 45, 56),
                        Color.FromArgb(59, 66, 82), Color.FromArgb(67, 76, 94),
                        Color.FromArgb(136, 192, 208), Color.FromArgb(236, 239, 244));
                    ActiveThemeName = "Nord";
                    break;
                default:
                    throw new ArgumentException("Unknown theme preset: " + name);
            }
        }

        private static void SetColors(Color main, Color top, Color panel, Color button, Color accent, Color text)
        {
            MainBg = main;
            TopBarBg = top;
            PanelBg = panel;
            ButtonBg = button;
            AccentColor = accent;
            TextColor = text;
        }

        private static ThemeData Capture()
        {
            return new ThemeData
            {
                Name = ActiveThemeName ?? "Custom",
                MainBg = MainBg.ToArgb(),
                TopBarBg = TopBarBg.ToArgb(),
                PanelBg = PanelBg.ToArgb(),
                ButtonBg = ButtonBg.ToArgb(),
                AccentColor = AccentColor.ToArgb(),
                TextColor = TextColor.ToArgb()
            };
        }

        private static void Apply(ThemeData data)
        {
            if (data == null) throw new InvalidDataException("The theme file is empty or invalid.");
            MainBg = Color.FromArgb(data.MainBg);
            TopBarBg = Color.FromArgb(data.TopBarBg);
            PanelBg = Color.FromArgb(data.PanelBg);
            ButtonBg = Color.FromArgb(data.ButtonBg);
            AccentColor = Color.FromArgb(data.AccentColor);
            TextColor = Color.FromArgb(data.TextColor);
            ActiveThemeName = string.IsNullOrWhiteSpace(data.Name) ? "Custom" : data.Name;
        }

        public static void LoadTheme()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    Apply(JsonConvert.DeserializeObject<ThemeData>(File.ReadAllText(ConfigPath)));
                    return;
                }

                // Keep compatibility with the original six-line theme.cfg format.
                if (File.Exists(LegacyConfigPath))
                {
                    string[] lines = File.ReadAllLines(LegacyConfigPath);
                    if (lines.Length >= 6)
                    {
                        MainBg = Color.FromArgb(int.Parse(lines[0]));
                        TopBarBg = Color.FromArgb(int.Parse(lines[1]));
                        PanelBg = Color.FromArgb(int.Parse(lines[2]));
                        ButtonBg = Color.FromArgb(int.Parse(lines[3]));
                        AccentColor = Color.FromArgb(int.Parse(lines[4]));
                        TextColor = Color.FromArgb(int.Parse(lines[5]));
                        ActiveThemeName = "Custom";
                        SaveTheme();
                    }
                }
            }
            catch
            {
                // A malformed saved theme should not prevent the application from opening.
            }
        }

        public static void SaveTheme()
        {
            File.WriteAllText(ConfigPath, JsonConvert.SerializeObject(Capture(), Formatting.Indented));
        }

        public static void ExportTheme(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("A file path is required.");
            File.WriteAllText(path, JsonConvert.SerializeObject(Capture(), Formatting.Indented));
        }

        public static void ImportTheme(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("The selected theme file could not be found.");

            ThemeData data = JsonConvert.DeserializeObject<ThemeData>(File.ReadAllText(path));
            Apply(data);
            SaveTheme();
        }

        public static void ResetToDefault()
        {
            ApplyPreset("Dark");
            SaveTheme();
        }
    }
}
