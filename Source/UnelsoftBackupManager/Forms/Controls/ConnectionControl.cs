using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms.Controls
{
    public class ConnectionControl : UserControl
    {
        public ComboBox cmbServerType;
        public TextBox txtIP, txtUser, txtPass;
        public NumericUpDown numPort;
        public TextBox txtBinPath;
        public Button btnBrowseBin;
        public NumericUpDown numTimeout;
        public CheckBox chkSsh;
        
        public Button btnTest;

        private Panel advancedPanel;
        private Label lblAdvancedToggle;

        public ConnectionControl()
        {
            this.Size = new Size(460, 350);
            this.BackColor = Color.White;
            
            int y = 10;
            int labelW = 90;
            int inputW = 340;

            // Header Icon simulation handled by Dialog title, but let's follow the internal layout request
            Label lblHeader = new Label { Text = "MySQL Server (TCP/IP)", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(64,64,64), AutoSize = true, Location = new Point(48, y) };
            Label lblIcon = new Label { Text = "🛢️", Font = new Font("Segoe UI Emoji", 16), AutoSize = true, Location = new Point(10, y - 5) };
            this.Controls.Add(lblHeader);
            this.Controls.Add(lblIcon);
            y += 40;

            // Server Type
            AddLabel("Server type", 10, y + 3);
            cmbServerType = new ComboBox { Location = new Point(100, y), Size = new Size(inputW, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbServerType.Items.Add("MySQL Server (TCP/IP)");
            cmbServerType.SelectedIndex = 0;
            this.Controls.Add(cmbServerType);
            y += 35;

            // Server Name & Port
            AddLabel("Server name", 10, y + 3);
            txtIP = new TextBox { Location = new Point(100, y), Size = new Size(200, 23), Text = "127.0.0.1" };
            this.Controls.Add(txtIP);
            
            AddLabel("Port", 310, y + 3);
            numPort = new NumericUpDown { Location = new Point(350, y), Size = new Size(90, 23), Minimum = 1, Maximum = 65535, Value = 3306 };
            this.Controls.Add(numPort);
            y += 40; // Spacing

            // Separator
             Panel sep = new Panel { BackColor = Color.WhiteSmoke, Height = 1, Width = 440, Location = new Point(10, y - 10) };
             this.Controls.Add(sep);

            // User
            AddLabel("User Name", 10, y + 3);
            txtUser = new TextBox { Location = new Point(100, y), Size = new Size(inputW, 23), Text = "root" };
            this.Controls.Add(txtUser);
            y += 30;

            // Password
            AddLabel("Password", 10, y + 3);
            txtPass = new TextBox { Location = new Point(100, y), Size = new Size(inputW, 23), PasswordChar = '•' };
            this.Controls.Add(txtPass);
            y += 30;

            // Advanced Settings Toggle
            lblAdvancedToggle = new Label { Text = "▼ Advanced settings", ForeColor = Color.SteelBlue, Cursor = Cursors.Hand, AutoSize = true, Location = new Point(10, y) };
            lblAdvancedToggle.Font = new Font("Segoe UI", 9, FontStyle.Underline);
            lblAdvancedToggle.Click += (s, e) => ToggleAdvanced();
            this.Controls.Add(lblAdvancedToggle);
            y += 25;

            // Advanced Panel
            advancedPanel = new Panel { Location = new Point(10, y), Size = new Size(440, 100), Visible = true }; 
            // Default visible to match "not hidden" logic or let's hide it initially? User screenshot has it expanded.
            // Let's keep it visible or handle logic.
            this.Controls.Add(advancedPanel);

            // Path to Bin
            Label lblBin = new Label { Text = "Path to MySQL bin folder", AutoSize = true, Location = new Point(0, 0), ForeColor = Color.Gray };
            advancedPanel.Controls.Add(lblBin);
            
            txtBinPath = new TextBox { Location = new Point(0, 20), Size = new Size(390, 23) };
            advancedPanel.Controls.Add(txtBinPath);
            
            btnBrowseBin = new Button { Text = "...", Location = new Point(400, 19), Size = new Size(30, 25) };
            btnBrowseBin.Click += (s, e) => {
                 using(var fbd = new FolderBrowserDialog()) {
                     if(fbd.ShowDialog() == DialogResult.OK) txtBinPath.Text = fbd.SelectedPath;
                 }
            };
            advancedPanel.Controls.Add(btnBrowseBin);

            // Timeout
            Label lblTimeout = new Label { Text = "Timeout", AutoSize = true, Location = new Point(0, 55) };
            advancedPanel.Controls.Add(lblTimeout);
            numTimeout = new NumericUpDown { Location = new Point(60, 52), Size = new Size(50, 23), Value = 30 };
            advancedPanel.Controls.Add(numTimeout);

            // SSH (Visual only currently)
            chkSsh = new CheckBox { Text = "Connect using SSH tunnel", Location = new Point(0, 80), AutoSize = true };
            advancedPanel.Controls.Add(chkSsh);

            // Test Button (at bottom of control, Dialog handles Save)
            btnTest = new Button();
            btnTest.Text = "Test Connection";
            btnTest.Size = new Size(120, 30);
            btnTest.Location = new Point(10, this.Height - 40); // Bottom Left
            btnTest.FlatStyle = FlatStyle.System; // Standard look
            this.Controls.Add(btnTest);
        }

        private void AddLabel(string text, int x, int y)
        {
            var l = new Label { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(64,64,64) };
            this.Controls.Add(l);
        }

        private void ToggleAdvanced()
        {
            advancedPanel.Visible = !advancedPanel.Visible;
            lblAdvancedToggle.Text = advancedPanel.Visible ? "▼ Advanced settings" : "▶ Advanced settings";
        }
    }
}
