using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms.Controls
{
    public class DbSelectionControl : UserControl
    {
        public CheckedListBox CheckList;
        public CheckBox ChkAllNonSystem;
        public CheckBox ChkShowSystem;
        
        // Backup Options
        public CheckBox ChkSubfolder;
        public CheckBox ChkOneByOne;
        public CheckBox ChkStructure;
        public CheckBox ChkData;
        
        public LinkLabel LnkMoreSettings;
        public Action OnMoreSettingsClicked;

        public DbSelectionControl()
        {
            this.Size = new Size(500, 500); // Increased size
            this.BackColor = Color.White;

            int y = 10;
            
            // --- Top Section: Filters ---
            ChkAllNonSystem = new CheckBox { Text = "Backup all non-system databases", AutoSize = true, Location = new Point(10, y) };
            this.Controls.Add(ChkAllNonSystem);
            y += 25;

            ChkShowSystem = new CheckBox { Text = "Show system databases", AutoSize = true, Location = new Point(10, y) };
            this.Controls.Add(ChkShowSystem);
            y += 30;

            // --- Middle Section: List ---
            // List Container with Border
            Panel listPanel = new Panel();
            listPanel.Location = new Point(10, y);
            listPanel.Size = new Size(this.Width - 20, 200); // Fixed height for list
            listPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            listPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(listPanel);

            CheckList = new CheckedListBox();
            CheckList.Dock = DockStyle.Fill;
            CheckList.BorderStyle = BorderStyle.None;
            CheckList.BackColor = Color.White;
            CheckList.CheckOnClick = true;
            listPanel.Controls.Add(CheckList);
            
            y += 210;

            // --- Bottom Section: Backup Options ---
            Label lblOptions = new Label { Text = "Backup options", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(10, y), AutoSize = true };
            // Add icon if possible? Using text for now.
            this.Controls.Add(lblOptions);
            y += 25;

            ChkSubfolder = new CheckBox { Text = "Place the backups for each database into its own subfolder", Location = new Point(20, y), AutoSize = true };
            this.Controls.Add(ChkSubfolder);
            y += 25;

            ChkOneByOne = new CheckBox { Text = "Backup one DB, send, repeat (as opposed to backup all, then send all)", Location = new Point(20, y), AutoSize = true };
            this.Controls.Add(ChkOneByOne);
            y += 25;
            
            // Info icon logic omitted for brevity
            
            ChkStructure = new CheckBox { Text = "Structure", Location = new Point(20, y), AutoSize = true, Checked = true };
            this.Controls.Add(ChkStructure);
            y += 25;
            
            ChkData = new CheckBox { Text = "Data", Location = new Point(20, y), AutoSize = true, Checked = true };
            this.Controls.Add(ChkData);
            y += 25;

            LnkMoreSettings = new LinkLabel { Text = "More settings...", Location = new Point(20, y), AutoSize = true };
            LnkMoreSettings.Click += (s, e) => OnMoreSettingsClicked?.Invoke();
            this.Controls.Add(LnkMoreSettings);
            y += 30;

            // System User Gear
            Label lblUser = new Label { Text = "Run this job as user SYSTEM", Location = new Point(20, y), AutoSize = true };
            this.Controls.Add(lblUser);
            
            Label lblGear = new Label { Text = "⚙", Location = new Point(lblUser.Right + 5, y), AutoSize = true, ForeColor = Color.Blue, Cursor = Cursors.Hand };
            this.Controls.Add(lblGear);
        }
    }
}
