using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms.Controls
{
    public class DashboardCard : UserControl
    {
        private Panel headerPanel;
        private Label lblTitle;
        private Label lblIcon;
        private Label lblSummary; // New Summary Label
        private Label btnConfig;  // Gear Button
        public CheckBox ToggleSwitch;

        public event EventHandler ProcessConfig;

        public DashboardCard()
        {
            this.BackColor = Color.White;
            this.Padding = new Padding(1);
            this.Size = new Size(400, 100);

            // 1. Main Layout Container (Table)
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.Margin = new Padding(0);
            layout.Padding = new Padding(0);
            layout.RowCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F)); // Header Height
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Body Height
            this.Controls.Add(layout);

            // 2. Header Section (Row 0)
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.BackColor = Color.White;
            headerPanel.Margin = new Padding(0);
            layout.Controls.Add(headerPanel, 0, 0);

            // Icon (Left)
            lblIcon = new Label();
            lblIcon.Text = "🔧";
            lblIcon.Font = new Font("Segoe UI Emoji", 14);
            lblIcon.AutoSize = true;
            lblIcon.Location = new Point(10, 5);
            headerPanel.Controls.Add(lblIcon);

            // Title
            lblTitle = new Label();
            lblTitle.Text = "Card Title";
            lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(64, 64, 64);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(45, 8);
            headerPanel.Controls.Add(lblTitle);

            // Gear/Config Button (Right)
            btnConfig = new Label();
            btnConfig.Text = "⚙";
            btnConfig.Font = new Font("Segoe UI Emoji", 14);
            btnConfig.Cursor = Cursors.Hand;
            btnConfig.AutoSize = true;
            btnConfig.ForeColor = Color.SteelBlue;
            btnConfig.Location = new Point(this.Width - 40, 5);
            btnConfig.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfig.Click += (s, e) => ProcessConfig?.Invoke(this, EventArgs.Empty);
            btnConfig.MouseEnter += (s, e) => btnConfig.ForeColor = Color.DarkBlue;
            btnConfig.MouseLeave += (s, e) => btnConfig.ForeColor = Color.SteelBlue;
            headerPanel.Controls.Add(btnConfig);

            // Toggle Switch
            ToggleSwitch = new CheckBox();
            ToggleSwitch.Appearance = Appearance.Button;
            ToggleSwitch.Text = "";
            ToggleSwitch.Size = new Size(40, 20);
            ToggleSwitch.Location = new Point(this.Width - 90, 8);
            ToggleSwitch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ToggleSwitch.FlatStyle = FlatStyle.Flat;
            ToggleSwitch.FlatAppearance.BorderSize = 0;
            ToggleSwitch.BackColor = Color.LightGray;
            ToggleSwitch.Visible = false;
            headerPanel.Controls.Add(ToggleSwitch);

            // 3. Summary Body (Row 1)
            lblSummary = new Label();
            lblSummary.Text = "Not configured";
            lblSummary.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblSummary.ForeColor = Color.Black; // Ensure contrast
            lblSummary.AutoSize = false;
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.TextAlign = ContentAlignment.TopLeft;
            lblSummary.Padding = new Padding(45, 5, 10, 10); // Internal padding for text offset
            layout.Controls.Add(lblSummary, 0, 1);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title { get { return lblTitle.Text; } set { lblTitle.Text = value; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icon { get { return lblIcon.Text; } set { lblIcon.Text = value; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Summary { get { return lblSummary.Text; } set { lblSummary.Text = value; } }
        
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowSwitch 
        { 
            get { return ToggleSwitch.Visible; } 
            set { ToggleSwitch.Visible = value; } 
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsSwitchOn
        {
            get { return ToggleSwitch.Checked; }
            set { ToggleSwitch.Checked = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SummaryColor { get { return lblSummary.ForeColor; } set { lblSummary.ForeColor = value; } }
    }
}
