namespace snapse
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.topPanel = new System.Windows.Forms.Panel();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.closeButton = new System.Windows.Forms.Button();
            this.minimizeButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.tabsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.LogsTextBox = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.openFileButton = new System.Windows.Forms.Button();
            this.executeFileButton = new System.Windows.Forms.Button();
            this.saveFileButton = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.topPanel.Controls.Add(this.logoPictureBox);
            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Controls.Add(this.settingsButton);
            this.topPanel.Controls.Add(this.minimizeButton);
            this.topPanel.Controls.Add(this.closeButton);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(800, 32);
            this.topPanel.TabIndex = 0;
            this.topPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.topPanel_MouseDown);
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.logoPictureBox.Location = new System.Drawing.Point(6, 2);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(28, 28);
            this.logoPictureBox.TabIndex = 4;
            this.logoPictureBox.TabStop = false;
            this.logoPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.topPanel_MouseDown);
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.titleLabel.Location = new System.Drawing.Point(365, 7);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(65, 17);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Synapse X";
            this.titleLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.topPanel_MouseDown);
            // 
            // closeButton
            // 
            this.closeButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.closeButton.FlatAppearance.BorderSize = 0;
            this.closeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.closeButton.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.closeButton.Location = new System.Drawing.Point(764, 0);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(36, 32);
            this.closeButton.TabIndex = 1;
            this.closeButton.Text = "✕";
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // minimizeButton
            // 
            this.minimizeButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.minimizeButton.FlatAppearance.BorderSize = 0;
            this.minimizeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.minimizeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.minimizeButton.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.minimizeButton.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.minimizeButton.Location = new System.Drawing.Point(728, 0);
            this.minimizeButton.Name = "minimizeButton";
            this.minimizeButton.Size = new System.Drawing.Size(36, 32);
            this.minimizeButton.TabIndex = 2;
            this.minimizeButton.Text = "—";
            this.minimizeButton.Click += new System.EventHandler(this.minimizeButton_Click);
            // 
            // settingsButton
            // 
            this.settingsButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.settingsButton.FlatAppearance.BorderSize = 0;
            this.settingsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.settingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsButton.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.settingsButton.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.settingsButton.Location = new System.Drawing.Point(692, 0);
            this.settingsButton.Name = "settingsButton";
            this.settingsButton.Size = new System.Drawing.Size(36, 32);
            this.settingsButton.TabIndex = 3;
            this.settingsButton.Text = "⚙";
            this.settingsButton.Click += new System.EventHandler(this.settingsButton_Click);
            // 
            // tabsFlowPanel
            // 
            this.tabsFlowPanel.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.tabsFlowPanel.Location = new System.Drawing.Point(10, 40);
            this.tabsFlowPanel.Name = "tabsFlowPanel";
            this.tabsFlowPanel.Size = new System.Drawing.Size(635, 24);
            this.tabsFlowPanel.TabIndex = 4;
            this.tabsFlowPanel.WrapContents = false;
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox1.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.richTextBox1.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.richTextBox1.Location = new System.Drawing.Point(10, 64);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(635, 315);
            this.richTextBox1.TabIndex = 6;
            this.richTextBox1.Text = "";
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // LogsTextBox
            // 
            this.LogsTextBox.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.LogsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.LogsTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.LogsTextBox.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.LogsTextBox.Location = new System.Drawing.Point(655, 64);
            this.LogsTextBox.Multiline = true;
            this.LogsTextBox.Name = "LogsTextBox";
            this.LogsTextBox.ReadOnly = true;
            this.LogsTextBox.Size = new System.Drawing.Size(135, 315);
            this.LogsTextBox.TabIndex = 7;
            // 
            // button2 (Execute)
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.button2.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.button2.Location = new System.Drawing.Point(10, 388);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(88, 30);
            this.button2.TabIndex = 8;
            this.button2.Text = "Execute";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.Button2_Click);
            // 
            // clearButton
            // 
            this.clearButton.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.clearButton.FlatAppearance.BorderSize = 0;
            this.clearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.clearButton.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.clearButton.Location = new System.Drawing.Point(104, 388);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(88, 30);
            this.clearButton.TabIndex = 9;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = false;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            //
            // openFileButton
            //
            this.openFileButton.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.openFileButton.FlatAppearance.BorderSize = 0;
            this.openFileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openFileButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.openFileButton.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.openFileButton.Location = new System.Drawing.Point(198, 388);
            this.openFileButton.Name = "openFileButton";
            this.openFileButton.Size = new System.Drawing.Size(88, 30);
            this.openFileButton.TabIndex = 10;
            this.openFileButton.Text = "Open File";
            this.openFileButton.UseVisualStyleBackColor = false;
            this.openFileButton.Click += new System.EventHandler(this.openFileButton_Click);
            //
            // executeFileButton
            //
            this.executeFileButton.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.executeFileButton.FlatAppearance.BorderSize = 0;
            this.executeFileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.executeFileButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.executeFileButton.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.executeFileButton.Location = new System.Drawing.Point(292, 388);
            this.executeFileButton.Name = "executeFileButton";
            this.executeFileButton.Size = new System.Drawing.Size(92, 30);
            this.executeFileButton.TabIndex = 11;
            this.executeFileButton.Text = "Execute File";
            this.executeFileButton.UseVisualStyleBackColor = false;
            this.executeFileButton.Click += new System.EventHandler(this.executeFileButton_Click);
            //
            // saveFileButton
            //
            this.saveFileButton.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.saveFileButton.FlatAppearance.BorderSize = 0;
            this.saveFileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveFileButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.saveFileButton.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.saveFileButton.Location = new System.Drawing.Point(390, 388);
            this.saveFileButton.Name = "saveFileButton";
            this.saveFileButton.Size = new System.Drawing.Size(88, 30);
            this.saveFileButton.TabIndex = 12;
            this.saveFileButton.Text = "Save File";
            this.saveFileButton.UseVisualStyleBackColor = false;
            this.saveFileButton.Click += new System.EventHandler(this.saveFileButton_Click);
            //
            // button1 (Attach)
            //
            this.button1.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.button1.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.button1.Location = new System.Drawing.Point(702, 388);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 30);
            this.button1.TabIndex = 13;
            this.button1.Text = "Attach";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_ClickAsync);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(800, 428);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.saveFileButton);
            this.Controls.Add(this.executeFileButton);
            this.Controls.Add(this.openFileButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.LogsTextBox);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.tabsFlowPanel);
            this.Controls.Add(this.topPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Synapse X";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button minimizeButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.FlowLayoutPanel tabsFlowPanel;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.TextBox LogsTextBox;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button openFileButton;
        private System.Windows.Forms.Button executeFileButton;
        private System.Windows.Forms.Button saveFileButton;
        private System.Windows.Forms.Button button1;
    }
}