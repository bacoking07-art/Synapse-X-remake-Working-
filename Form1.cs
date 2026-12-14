using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuorumAPI;

namespace snapse
{
    public partial class Form1 : Form
    {
        private bool button1Clicked = false;
        private ArrayList scriptContents = new ArrayList();
        private ArrayList scriptTitles = new ArrayList();
        private int activeTabIndex = 0;
        private int tabCounter = 1;
        private bool isHighlighting = false;

        // Custom delegates compatible with C# 7.3 (avoids <Color> generic brackets)
        private delegate Color ColorGetter();
        private delegate void ColorSetter(Color c);

        // Line Numbers Gutter & Autocomplete
        private Panel lineNumberPanel;
        private ListBox autoCompleteBox;
        private readonly string[] luaKeywords = new string[]
        {
            "and", "break", "do", "else", "elseif", "end", "false", "for", "function",
            "if", "in", "local", "nil", "not", "or", "repeat", "return", "then", "true",
            "until", "while", "print()", "warn()", "error()", "pairs()", "ipairs()",
            "tonumber()", "tostring()", "type()", "task.wait()", "task.spawn()",
            "math.random()", "math.floor()", "string.format()", "table.insert()", "table.remove()"
        };

        // Win32 APIs for window dragging & flicker-free syntax highlighting
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private const int WM_SETREDRAW = 0x0B;


        private QuorumModule quorum;

        
        public Form1()
        {
            InitializeComponent();
            ThemeManager.LoadTheme();
            QuorumAPI.QuorumModule.AutoUpdateLogs = true;
            QuorumAPI.QuorumModule.UseAutoUpdate = true;
            QuorumAPI.QuorumModule.UseAPIAutoUpdate = true;
            QuorumAPI.QuorumModule.UseDependencyChecker = true;
            QuorumAPI.QuorumModule.MsgBoxLogs = true;
            QuorumAPI.QuorumModule.DisableMissingWarning = false;
            quorum = new QuorumModule();
            quorum.SetBase("Rosemary");
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            LoadLogoFromExe(logoPictureBox);

            SetupEditorFeatures();
            SetupLineNumbers();
            AddNewScriptTab("Script 1", "");
            ApplyTheme();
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

        // --- THEME APPLICATION ---
        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.MainBg;
            topPanel.BackColor = ThemeManager.TopBarBg;
            titleLabel.ForeColor = ThemeManager.TextColor;
            closeButton.ForeColor = ThemeManager.TextColor;
            minimizeButton.ForeColor = ThemeManager.TextColor;
            settingsButton.ForeColor = ThemeManager.TextColor;

            tabsFlowPanel.BackColor = ThemeManager.MainBg;
            richTextBox1.BackColor = ThemeManager.PanelBg;
            LogsTextBox.BackColor = ThemeManager.PanelBg;
            LogsTextBox.ForeColor = ThemeManager.TextColor;

            if (lineNumberPanel != null)
            {
                lineNumberPanel.BackColor = ThemeManager.TopBarBg;
                lineNumberPanel.Invalidate();
            }

            Button[] actionButtons = new Button[]
            {
                button1, button2, clearButton, openFileButton, executeFileButton, saveFileButton
            };
            foreach (Button btn in actionButtons)
            {
                btn.BackColor = ThemeManager.ButtonBg;
                btn.ForeColor = ThemeManager.TextColor;
            }

            RenderTabs();
            HighlightSyntaxAndErrors();
        }

        // --- LINE NUMBERS GUTTER ---
        private void SetupLineNumbers()
        {
            int gutterWidth = 36;

            lineNumberPanel = new Panel
            {
                Location = new Point(richTextBox1.Left, richTextBox1.Top),
                Size = new Size(gutterWidth, richTextBox1.Height),
                BackColor = ThemeManager.TopBarBg
            };

            richTextBox1.Left += gutterWidth;
            richTextBox1.Width -= gutterWidth;

            lineNumberPanel.Paint += LineNumberPanel_Paint;
            this.Controls.Add(lineNumberPanel);
            lineNumberPanel.BringToFront();

            richTextBox1.VScroll += (s, e) => lineNumberPanel.Invalidate();
            richTextBox1.TextChanged += (s, e) => lineNumberPanel.Invalidate();
            richTextBox1.FontChanged += (s, e) => lineNumberPanel.Invalidate();
            richTextBox1.Resize += (s, e) => lineNumberPanel.Invalidate();
        }

        private void LineNumberPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(lineNumberPanel.BackColor);

            using (Pen borderPen = new Pen(Color.FromArgb(58, 58, 58)))
            {
                e.Graphics.DrawLine(borderPen, lineNumberPanel.Width - 1, 0, lineNumberPanel.Width - 1, lineNumberPanel.Height);
            }

            int firstIndex = richTextBox1.GetCharIndexFromPosition(new Point(0, 1));
            int firstLine = richTextBox1.GetLineFromCharIndex(firstIndex);

            int lastIndex = richTextBox1.GetCharIndexFromPosition(new Point(0, richTextBox1.ClientSize.Height));
            int lastLine = richTextBox1.GetLineFromCharIndex(lastIndex);

            using (Brush textBrush = new SolidBrush(Color.FromArgb(135, 135, 135)))
            using (StringFormat format = new StringFormat { Alignment = StringAlignment.Far })
            {
                for (int i = firstLine; i <= lastLine + 1; i++)
                {
                    int charIndex = richTextBox1.GetFirstCharIndexFromLine(i);
                    if (charIndex == -1 && i > 0) break;

                    Point pos = richTextBox1.GetPositionFromCharIndex(Math.Max(0, charIndex));
                    RectangleF rect = new RectangleF(0, pos.Y, lineNumberPanel.Width - 6, richTextBox1.Font.Height + 2);
                    e.Graphics.DrawString((i + 1).ToString(), richTextBox1.Font, textBrush, rect, format);
                }
            }
        }

        // --- SYNTAX HIGHLIGHTING, AUTO-PAIRS & ERROR MARKS ---
        private void SetupEditorFeatures()
        {
            autoCompleteBox = new ListBox
            {
                Visible = false,
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.FromArgb(240, 240, 240),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5F),
                Size = new Size(190, 120)
            };

            autoCompleteBox.Click += (s, e) => InsertAutoCompleteSelection();

            this.Controls.Add(autoCompleteBox);
            autoCompleteBox.BringToFront();

            richTextBox1.KeyDown += RichTextBox1_KeyDown;
            richTextBox1.KeyPress += RichTextBox1_KeyPress;
            richTextBox1.KeyUp += RichTextBox1_KeyUp;
            richTextBox1.Click += (s, e) => autoCompleteBox.Visible = false;
        }

        private void RichTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char openChar = e.KeyChar;
            char closeChar = (char)0;
            char sq = (char)39;

            if (openChar == '(') closeChar = ')';
            else if (openChar == '{') closeChar = '}';
            else if (openChar == '[') closeChar = ']';
            else if (openChar == '"') closeChar = '"';
            else if (openChar == sq) closeChar = sq;

            int pos = richTextBox1.SelectionStart;

            if ((openChar == ')' || openChar == '}' || openChar == ']' || openChar == '"' || openChar == sq) &&
                pos < richTextBox1.Text.Length && richTextBox1.Text[pos] == openChar)
            {
                richTextBox1.SelectionStart = pos + 1;
                e.Handled = true;
                return;
            }

            if (closeChar != (char)0)
            {
                e.Handled = true;
                richTextBox1.SelectedText = openChar.ToString() + closeChar.ToString();
                richTextBox1.SelectionStart = pos + 1;
            }
        }

        private void HighlightSyntaxAndErrors()
        {
            if (isHighlighting) return;
            isHighlighting = true;

            int savedStart = richTextBox1.SelectionStart;
            int savedLength = richTextBox1.SelectionLength;

            SendMessage(richTextBox1.Handle, WM_SETREDRAW, 0, 0);

            try
            {
                richTextBox1.SelectAll();
                richTextBox1.SelectionColor = ThemeManager.TextColor;
                richTextBox1.SelectionBackColor = richTextBox1.BackColor;
                richTextBox1.SelectionFont = new Font(richTextBox1.Font, FontStyle.Regular);

                string text = richTextBox1.Text;

                // 1. Numbers (Bright Mint Green)
                ApplyRegexStyle(@"\b\d+(\.\d+)?\b", Color.FromArgb(165, 230, 150), FontStyle.Regular);

                // 2. Lua Keywords (Vibrant Sky Blue + Bold)
                ApplyRegexStyle(@"\b(and|break|do|else|elseif|end|false|for|function|if|in|local|nil|not|or|repeat|return|then|true|until|while)\b",
Color.FromArgb(75, 175, 255), FontStyle.Bold);
                // 3. Built-in Libraries & Globals (Cyan-Teal + Bold)
                ApplyRegexStyle(@"\b(print|warn|error|pairs|ipairs|tonumber|tostring|type|task|math|string|table|game|workspace|script)\b",
                Color.FromArgb(78, 201, 176), FontStyle.Bold);
                // 4. Function Calls before '(' (Bright Gold Yellow + Bold)
                ApplyRegexStyle(@"\b[a-zA-Z_]\w*(?=\s*\x28)", Color.FromArgb(255, 225, 130), FontStyle.Bold);
                // 5. Strings "..." and '...' (Warm Coral Orange)
                ApplyRegexStyle(@"""[^""]*""|'[^']*'", Color.FromArgb(245, 155, 115), FontStyle.Regular);
                // 6. Comments --... (Rich Green + Italic)
                ApplyRegexStyle(@"--.*$", Color.FromArgb(95, 195, 85), FontStyle.Italic, RegexOptions.Multiline);
                // 7. Live Error Detection
                MarkSyntaxErrors(text);
            }
            finally
            {
                richTextBox1.Select(savedStart, savedLength);
                SendMessage(richTextBox1.Handle, WM_SETREDRAW, 1, 0);
                richTextBox1.Invalidate();
                isHighlighting = false;
            }
        }
        private void ApplyRegexStyle(string pattern, Color color, FontStyle style, RegexOptions options = RegexOptions.None)
        {
            foreach (Match m in Regex.Matches(richTextBox1.Text, pattern, options))
            {
                richTextBox1.Select(m.Index, m.Length);
                richTextBox1.SelectionColor = color;
                richTextBox1.SelectionFont = new Font(richTextBox1.Font, style);
            }
        }
        private void MarkSyntaxErrors(string text)
        {
            ArrayList bracketPositions = new ArrayList();
            ArrayList bracketChars = new ArrayList();
            bool inSingleQuote = false;
            bool inDoubleQuote = false;
            int quoteStart = -1;
            char sq = (char)39;
            char bs = (char)92;
            char nl = (char)10;
            char cr = (char)13;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (!inSingleQuote && !inDoubleQuote && c == '-' && i + 1 < text.Length && text[i + 1] == '-')
                {
                    while (i < text.Length && text[i] != nl) i++;
                    continue;
                }
                if (c == '"' && !inSingleQuote && (i == 0 || text[i - 1] != bs))
                {
                    if (!inDoubleQuote) { inDoubleQuote = true; quoteStart = i; }
                    else { inDoubleQuote = false; quoteStart = -1; }
                    continue;
                }
                if (c == sq && !inDoubleQuote && (i == 0 || text[i - 1] != bs))
                {
                    if (!inSingleQuote) { inSingleQuote = true; quoteStart = i; }
                    else { inSingleQuote = false; quoteStart = -1; }
                    continue;
                }
                if (inSingleQuote || inDoubleQuote) continue;
                if (c == '(' || c == '{' || c == '[')
                {
                    bracketPositions.Add(i);
                    bracketChars.Add(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (bracketChars.Count == 0)
                    {
                        HighlightErrorAt(i, 1);
                    }
                    else
                    {
                        int last = bracketChars.Count - 1;
                        char open = (char)bracketChars[last];
                        int openPos = (int)bracketPositions[last];
                        bracketChars.RemoveAt(last);
                        bracketPositions.RemoveAt(last);
                        if ((open == '(' && c != ')') || (open == '{' && c != '}') || (open == '[' && c != ']'))
                        {
                            HighlightErrorAt(openPos, 1);
                            HighlightErrorAt(i, 1);
                        }
                    }
                }
            }
            foreach (int pos in bracketPositions)
            {
                HighlightErrorAt(pos, 1);
            }
            if ((inSingleQuote || inDoubleQuote) && quoteStart >= 0)
            {
                int lineEnd = text.IndexOf(nl, quoteStart);
                int len = (lineEnd == -1 ? text.Length : lineEnd) - quoteStart;
                HighlightErrorAt(quoteStart, Math.Max(1, len));
            }
            ArrayList blockList = new ArrayList();
            foreach (Match m in Regex.Matches(text, @"\b(function|if|for|while|end)\b"))
            {
                string word = m.Value;
                if (word == "function" || word == "if" || word == "for" || word == "while")
                {
                    blockList.Add(m);
                }
                else if (word == "end")
                {
                    if (blockList.Count == 0)
                    {
                        HighlightErrorAt(m.Index, m.Length);
                    }
                    else
                    {
                        blockList.RemoveAt(blockList.Count - 1);
                    }
                }
            }
            foreach (Match unclosed in blockList)
            {
                HighlightErrorAt(unclosed.Index, unclosed.Length);
            }
            int lineStart = 0;
            string[] lines = text.Split(nl);
            foreach (string rawLine in lines)
            {
                string trimmed = rawLine.Trim();
                if (!string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith("--"))
                {
                    bool isValidStatement =
                    Regex.IsMatch(trimmed, @"^(local|function|if|elseif|else|end|for|while|repeat|until|return|break|do)\b") ||
                    trimmed.Contains("=") ||
                    (trimmed.Contains("(") && trimmed.Contains(")")) ||
                    trimmed == "{" || trimmed == "}" || trimmed == "}," || trimmed == ")";
                    if (!isValidStatement)
                    {
                        HighlightErrorAt(lineStart, rawLine.TrimEnd(cr).Length);
                    }
                }
                lineStart += rawLine.Length + 1;
            }
        }
        private void HighlightErrorAt(int index, int length)
        {
            if (length <= 0) return;
            richTextBox1.Select(index, length);
            richTextBox1.SelectionColor = Color.FromArgb(255, 90, 90);
            richTextBox1.SelectionBackColor = Color.FromArgb(145, 25, 25);
            richTextBox1.SelectionFont = new Font(richTextBox1.Font, FontStyle.Underline | FontStyle.Bold);
        }
        // --- LUA AUTOCOMPLETE POPUP ---
        private void RichTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            char sq = (char)39;
            if (e.KeyCode == Keys.Back && richTextBox1.SelectionStart > 0 && richTextBox1.SelectionStart < richTextBox1.Text.Length)
            {
                int pos = richTextBox1.SelectionStart;
                char prev = richTextBox1.Text[pos - 1];
                char next = richTextBox1.Text[pos];
                if ((prev == '(' && next == ')') || (prev == '{' && next == '}') ||
                (prev == '[' && next == ']') || (prev == '"' && next == '"') || (prev == sq && next == sq))
                {
                    richTextBox1.Select(pos - 1, 2);
                    richTextBox1.SelectedText = "";
                    e.SuppressKeyPress = true;
                    return;
                }
            }
            if (!autoCompleteBox.Visible) return;
            if (e.KeyCode == Keys.Down)
            {
                if (autoCompleteBox.SelectedIndex < autoCompleteBox.Items.Count - 1)
                    autoCompleteBox.SelectedIndex++;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                if (autoCompleteBox.SelectedIndex > 0)
                    autoCompleteBox.SelectedIndex--;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
            {
                InsertAutoCompleteSelection();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                autoCompleteBox.Visible = false;
                e.SuppressKeyPress = true;
            }
        }
        private void RichTextBox1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down ||
            e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab || e.KeyCode == Keys.Escape)
                return;
            string currentWord = GetCurrentWord();
            if (string.IsNullOrEmpty(currentWord))
            {
                autoCompleteBox.Visible = false;
                return;
            }
            var matches = luaKeywords
            .Where(k => k.StartsWith(currentWord, StringComparison.OrdinalIgnoreCase))
            .ToArray();
            if (matches.Length == 0)
            {
                autoCompleteBox.Visible = false;
                return;
            }
            autoCompleteBox.Items.Clear();
            autoCompleteBox.Items.AddRange(matches);
            autoCompleteBox.SelectedIndex = 0;
            Point cursorPos = richTextBox1.GetPositionFromCharIndex(richTextBox1.SelectionStart);
            int popupX = richTextBox1.Left + cursorPos.X;
            int popupY = richTextBox1.Top + cursorPos.Y + 20;
            if (popupX + autoCompleteBox.Width > richTextBox1.Right)
                popupX = richTextBox1.Right - autoCompleteBox.Width;
            if (popupY + autoCompleteBox.Height > richTextBox1.Bottom)
                popupY = richTextBox1.Top + cursorPos.Y - autoCompleteBox.Height;
            autoCompleteBox.Location = new Point(popupX, popupY);
            autoCompleteBox.Visible = true;
            autoCompleteBox.BringToFront();
        }
        private string GetCurrentWord()
        {
            int pos = richTextBox1.SelectionStart;
            if (pos == 0) return "";
            string text = richTextBox1.Text;
            int start = pos - 1;
            while (start >= 0 && (char.IsLetterOrDigit(text[start]) || text[start] == '_' || text[start] == '.'))
            {
                start--;
            }
            start++;
            return text.Substring(start, pos - start);
        }
        private void InsertAutoCompleteSelection()
        {
            if (!autoCompleteBox.Visible || autoCompleteBox.SelectedItem == null) return;
            string selected = autoCompleteBox.SelectedItem.ToString();
            string currentWord = GetCurrentWord();
            int start = richTextBox1.SelectionStart - currentWord.Length;
            richTextBox1.Select(start, currentWord.Length);
            richTextBox1.SelectedText = selected;
            if (selected.EndsWith("()"))
            {
                richTextBox1.SelectionStart -= 1;
            }
            autoCompleteBox.Visible = false;
            richTextBox1.Focus();
        }
        // --- TAB SYSTEM ---
        private void AddNewScriptTab(string title, string content)
        {
            scriptTitles.Add(title);
            scriptContents.Add(content);
            activeTabIndex = scriptContents.Count - 1;
            richTextBox1.Text = content;
            HighlightSyntaxAndErrors();
            RenderTabs();
        }
        private void SwitchTab(int index)
        {
            if (index < 0 || index >= scriptContents.Count) return;
            scriptContents[activeTabIndex] = richTextBox1.Text;
            activeTabIndex = index;
            richTextBox1.Text = (string)scriptContents[activeTabIndex];
            HighlightSyntaxAndErrors();
            RenderTabs();
        }
        private void CloseTab(int index)
        {
            if (scriptContents.Count <= 1)
            {
                richTextBox1.Clear();
                scriptContents[0] = "";
                return;
            }
            scriptContents.RemoveAt(index);
            scriptTitles.RemoveAt(index);
            if (activeTabIndex >= scriptContents.Count)
                activeTabIndex = scriptContents.Count - 1;
            richTextBox1.Text = (string)scriptContents[activeTabIndex];
            HighlightSyntaxAndErrors();
            RenderTabs();
        }
        
        
        
        private void RenderTabs()
        {
            tabsFlowPanel.Controls.Clear();
            for (int i = 0; i < scriptTitles.Count; i++)
            {
                int index = i;
                bool isSelected = (i == activeTabIndex);
                Panel tabPanel = new Panel
                {
                    Size = new Size(82, 22),
                    Margin = new Padding(0, 0, 2, 0),
                    BackColor = isSelected ? ThemeManager.PanelBg : ThemeManager.ButtonBg,
                    Cursor = Cursors.Hand
                };
                Label nameLbl = new Label
                {
                    Text = (string)scriptTitles[i],
                    ForeColor = ThemeManager.TextColor,
                    Font = new Font("Segoe UI", 8.25F),
                    Location = new Point(5, 3),
                    Size = new Size(56, 16)
                };
                nameLbl.Click += (s, e) => SwitchTab(index);
                Label closeLbl = new Label
                {
                    Text = "×",
                    ForeColor = Color.FromArgb(180, 180, 180),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    Location = new Point(63, 2),
                    Size = new Size(16, 18),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                closeLbl.Click += (s, e) => CloseTab(index);
                tabPanel.Controls.Add(nameLbl);
                tabPanel.Controls.Add(closeLbl);
                tabsFlowPanel.Controls.Add(tabPanel);
            }
            Button addBtn = new Button
            {
                Text = "+",
                Size = new Size(22, 22),
                FlatStyle = FlatStyle.Flat,
                ForeColor = ThemeManager.TextColor,
                BackColor = ThemeManager.MainBg,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(2, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            addBtn.FlatAppearance.BorderSize = 0;
            addBtn.Click += (s, e) =>
            {
                tabCounter++;
                AddNewScriptTab("Script " + tabCounter, "");
            };
            tabsFlowPanel.Controls.Add(addBtn);
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (isHighlighting) return;
            if (activeTabIndex >= 0 && activeTabIndex < scriptContents.Count)
            {
                scriptContents[activeTabIndex] = richTextBox1.Text;
            }
            HighlightSyntaxAndErrors();
        }
        // --- CORE BUTTONS & LUA 5.5 EXECUTION ---
        private async void button1_ClickAsync(object sender, EventArgs e)
        {
            MessageBox.Show("Attach clicked!");
            await quorum.AttachAPI();
        }
        private async void Button2_Click(object sender, EventArgs e)
        {
            await quorum.ExecuteScript(richTextBox1.Text);
        }
        private void RunLinesInTerminal(string[] lines)
        {
            string tempScriptPath = Path.Combine(Application.StartupPath, "temp_script.lua");
            File.WriteAllLines(tempScriptPath, lines);
            string lua55Path = Path.Combine(Application.StartupPath, "lua55.exe");
            string luaDefaultPath = Path.Combine(Application.StartupPath, "lua.exe");
            char q = (char)34;
            string command;
            if (File.Exists(lua55Path))
                command = q + lua55Path + q + " " + q + tempScriptPath + q;
            else if (File.Exists(luaDefaultPath))
                command = q + luaDefaultPath + q + " " + q + tempScriptPath + q;
            else
                command = "lua55 " + q + tempScriptPath + q;
            Process.Start("cmd.exe", "/c " + q + command + " & ping -n 999999 127.0.0.1 >nul" + q);
        }
        private void clearButton_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }
        private void openFileButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Script Files (.lua;.txt)|.lua;.txt|All Files (.)|.";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string fileText = File.ReadAllText(ofd.FileName);
                    string fileName = Path.GetFileName(ofd.FileName);
                    AddNewScriptTab(fileName, fileText);
                    LogsTextBox.AppendText("Opened: " + fileName + Environment.NewLine);
                }
            }
        }
        private async void executeFileButton_Click(object sender, EventArgs e)
        {
            if (!button1Clicked)
            {
                LogsTextBox.AppendText("Please click Attach first!" + Environment.NewLine);
                return;
            }
            else
            {
                await quorum.ExecuteScript(richTextBox1.Text);
            }
        }
        private void saveFileButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Lua Script (.lua)|.lua|Text File (.txt)|.txt|All Files (.)|.";
                sfd.FileName = (string)scriptTitles[activeTabIndex];
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, richTextBox1.Text);
                    scriptTitles[activeTabIndex] = Path.GetFileName(sfd.FileName);
                    RenderTabs();
                    LogsTextBox.AppendText("Saved: " + Path.GetFileName(sfd.FileName) + Environment.NewLine);
                }
            }
        }
        // --- SETTINGS & THEME CREATOR ---
        private void settingsButton_Click(object sender, EventArgs e)
        {
            Form settingsForm = new Form
            {
                Text = "Settings & Theme Creator",
                Size = new Size(430, 570),
                MinimumSize = new Size(430, 570),
                MaximumSize = new Size(430, 570),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = ThemeManager.MainBg,
                ForeColor = ThemeManager.TextColor
            };

            CheckBox topMostCheck = new CheckBox
            {
                Text = "Always on Top",
                Checked = this.TopMost,
                Location = new Point(20, 16),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor
            };
            topMostCheck.CheckedChanged += (s, ev) => this.TopMost = topMostCheck.Checked;

            Label fontLabel = new Label
            {
                Text = "Editor Font Size:",
                Location = new Point(20, 49),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor
            };
            NumericUpDown fontSizeBox = new NumericUpDown
            {
                Minimum = 8,
                Maximum = 24,
                Value = Math.Max(8, Math.Min(24, (decimal)richTextBox1.Font.Size)),
                Location = new Point(145, 46),
                Width = 65,
                BackColor = ThemeManager.PanelBg,
                ForeColor = ThemeManager.TextColor
            };
            fontSizeBox.ValueChanged += (s, ev) =>
            {
                richTextBox1.Font = new Font("Consolas", (float)fontSizeBox.Value);
                HighlightSyntaxAndErrors();
            };

            Label presetLabel = new Label
            {
                Text = "Theme Preset",
                Location = new Point(20, 86),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            ComboBox presetSelector = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(145, 82),
                Size = new Size(245, 26),
                BackColor = ThemeManager.PanelBg,
                ForeColor = ThemeManager.TextColor
            };
            presetSelector.Items.AddRange(ThemeManager.PresetNames);
            string selectedPreset = ThemeManager.PresetNames.Contains(ThemeManager.ActiveThemeName)
                ? ThemeManager.ActiveThemeName : "Custom";
            presetSelector.SelectedItem = selectedPreset;

            List<Button> swatches = new List<Button>();
            Action refreshSwatches = () =>
            {
                Color[] current = {
                    ThemeManager.MainBg, ThemeManager.TopBarBg, ThemeManager.PanelBg,
                    ThemeManager.ButtonBg, ThemeManager.AccentColor, ThemeManager.TextColor
                };
                for (int i = 0; i < swatches.Count && i < current.Length; i++)
                {
                    swatches[i].BackColor = current[i];
                    swatches[i].ForeColor = current[i].GetBrightness() > 0.5f ? Color.Black : Color.White;
                }
            };

            presetSelector.SelectedIndexChanged += (s, ev) =>
            {
                if (presetSelector.SelectedItem == null) return;
                ThemeManager.ApplyPreset(presetSelector.SelectedItem.ToString());
                ThemeManager.SaveTheme();
                ApplyTheme();
                refreshSwatches();
            };

            Label themeHeader = new Label
            {
                Text = "Custom Theme Colors",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(20, 122),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor
            };
            settingsForm.Controls.Add(themeHeader);

            int yPos = 150;
            swatches.Add(AddColorPickerRow(settingsForm, "Main Background:", () => ThemeManager.MainBg, c => ThemeManager.MainBg = c, ref yPos));
            swatches.Add(AddColorPickerRow(settingsForm, "Top Bar:", () => ThemeManager.TopBarBg, c => ThemeManager.TopBarBg = c, ref yPos));
            swatches.Add(AddColorPickerRow(settingsForm, "Editor & Logs:", () => ThemeManager.PanelBg, c => ThemeManager.PanelBg = c, ref yPos));
            swatches.Add(AddColorPickerRow(settingsForm, "Buttons:", () => ThemeManager.ButtonBg, c => ThemeManager.ButtonBg = c, ref yPos));
            swatches.Add(AddColorPickerRow(settingsForm, "Accent:", () => ThemeManager.AccentColor, c => ThemeManager.AccentColor = c, ref yPos));
            swatches.Add(AddColorPickerRow(settingsForm, "Text:", () => ThemeManager.TextColor, c => ThemeManager.TextColor = c, ref yPos));

            Button importButton = new Button
            {
                Text = "Import JSON",
                Location = new Point(20, 345),
                Size = new Size(115, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeManager.ButtonBg,
                ForeColor = ThemeManager.TextColor
            };
            importButton.Click += (s, ev) =>
            {
                using (OpenFileDialog dialog = new OpenFileDialog { Filter = "Theme JSON (*.json)|*.json", Title = "Import Theme" })
                {
                    if (dialog.ShowDialog(settingsForm) == DialogResult.OK)
                    {
                        try
                        {
                            ThemeManager.ImportTheme(dialog.FileName);
                            ApplyTheme();
                            refreshSwatches();
                            presetSelector.SelectedItem = "Custom";
                            MessageBox.Show(settingsForm, "Theme imported successfully.", "Theme Creator", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(settingsForm, "Could not import this theme: " + ex.Message, "Theme Creator", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            };

            Button exportButton = new Button
            {
                Text = "Export JSON",
                Location = new Point(145, 345),
                Size = new Size(115, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeManager.ButtonBg,
                ForeColor = ThemeManager.TextColor
            };
            exportButton.Click += (s, ev) =>
            {
                using (SaveFileDialog dialog = new SaveFileDialog
                {
                    Filter = "Theme JSON (*.json)|*.json",
                    Title = "Export Theme",
                    FileName = (ThemeManager.ActiveThemeName ?? "Custom") + ".json"
                })
                {
                    if (dialog.ShowDialog(settingsForm) == DialogResult.OK)
                    {
                        try
                        {
                            ThemeManager.ExportTheme(dialog.FileName);
                            MessageBox.Show(settingsForm, "Theme exported successfully.", "Theme Creator", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(settingsForm, "Could not export this theme: " + ex.Message, "Theme Creator", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            };

            Button saveCustomButton = new Button
            {
                Text = "Save Custom",
                Location = new Point(270, 345),
                Size = new Size(120, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeManager.AccentColor,
                ForeColor = Color.White
            };
            saveCustomButton.Click += (s, ev) =>
            {
                ThemeManager.ActiveThemeName = "Custom";
                ThemeManager.SaveTheme();
                presetSelector.SelectedItem = "Custom";
                MessageBox.Show(settingsForm, "Custom theme saved.", "Theme Creator", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            Button previewLoaderBtn = new Button
            {
                Text = "Preview Loader",
                Location = new Point(20, 405),
                Size = new Size(175, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeManager.AccentColor,
                ForeColor = Color.White
            };
            previewLoaderBtn.FlatAppearance.BorderSize = 0;
            previewLoaderBtn.Click += (s, ev) =>
            {
                using (LoadingForm preview = new LoadingForm())
                    preview.ShowDialog(settingsForm);
            };

            Button resetThemeBtn = new Button
            {
                Text = "Reset Default",
                Location = new Point(215, 405),
                Size = new Size(175, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeManager.ButtonBg,
                ForeColor = ThemeManager.TextColor
            };
            resetThemeBtn.FlatAppearance.BorderSize = 0;
            resetThemeBtn.Click += (s, ev) =>
            {
                ThemeManager.ApplyPreset("Dark");
                ThemeManager.SaveTheme();
                ApplyTheme();
                refreshSwatches();
                presetSelector.SelectedItem = "Dark";
            };

            settingsForm.Controls.Add(topMostCheck);
            settingsForm.Controls.Add(fontLabel);
            settingsForm.Controls.Add(fontSizeBox);
            settingsForm.Controls.Add(presetLabel);
            settingsForm.Controls.Add(presetSelector);
            settingsForm.Controls.Add(importButton);
            settingsForm.Controls.Add(exportButton);
            settingsForm.Controls.Add(saveCustomButton);
            settingsForm.Controls.Add(previewLoaderBtn);
            settingsForm.Controls.Add(resetThemeBtn);
            settingsForm.ShowDialog(this);
        }
        private Button AddColorPickerRow(Form parent, string labelText, ColorGetter getColor, ColorSetter setColor, ref int y)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Location = new Point(20, y + 4),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor
            };
            Button colorSwatch = new Button
            {
                Location = new Point(285, y),
                Size = new Size(105, 24),
                FlatStyle = FlatStyle.Flat,
                BackColor = getColor(),
                Text = "Choose color",
                ForeColor = getColor().GetBrightness() > 0.5f ? Color.Black : Color.White
            };
            colorSwatch.FlatAppearance.BorderSize = 1;
            colorSwatch.FlatAppearance.BorderColor = Color.Gray;
            colorSwatch.Click += (s, e) =>
            {
                using (ColorDialog cd = new ColorDialog { Color = getColor(), FullOpen = true })
                {
                    if (cd.ShowDialog(parent) == DialogResult.OK)
                    {
                        setColor(cd.Color);
                        ThemeManager.ActiveThemeName = "Custom";
                        ThemeManager.SaveTheme();
                        ApplyTheme();
                        colorSwatch.BackColor = cd.Color;
                        colorSwatch.ForeColor = cd.Color.GetBrightness() > 0.5f ? Color.Black : Color.White;
                    }
                }
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(colorSwatch);
            y += 30;
            return colorSwatch;
        }
        // --- WINDOW DRAG & CONTROLS ---
        private void topPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }
        private void closeButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void minimizeButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void Form1_Load(object sender, EventArgs e) 
        {
        }
    }
}