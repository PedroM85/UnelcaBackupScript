using UnelsoftBackupManager.Forms.Controls;

namespace UnelsoftBackupManager.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            // Instantiation
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.lblJobTitle = new System.Windows.Forms.Label();
            this.btnJob1 = new System.Windows.Forms.Button();
            
            this.panelCenter = new System.Windows.Forms.FlowLayoutPanel();
            this.cardConn = new DashboardCard();
            this.cardDBs = new DashboardCard();
            this.cardDest = new DashboardCard();
            this.cardSched = new DashboardCard();
            this.cardEmail = new DashboardCard();
            this.btnSaveAll = new System.Windows.Forms.Button();

            this.ctrlConn = new ConnectionControl();
            this.ctrlDBs = new DbSelectionControl();
            this.ctrlSched = new ScheduleControl();
            this.ctrlEmail = new EmailControl();

            this.panelRight = new System.Windows.Forms.Panel();
            this.btnRunNow = new System.Windows.Forms.Button();
            this.lblHistTitle = new System.Windows.Forms.Label();
            this.rtbHistory = new System.Windows.Forms.RichTextBox();

            this.SuspendLayout();

            // Form props
            this.Text = "Unelsoft Backup Manager - Professional";
            this.Size = new System.Drawing.Size(950, 650);
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            // Layout
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.ColumnCount = 3;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F)); 
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F)); 
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.Controls.Add(this.mainLayout);

            // Left Sidebar
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(40, 50, 60);
            this.mainLayout.Controls.Add(this.panelSidebar, 0, 0);

            this.lblJobTitle.Text = "Backup Jobs";
            this.lblJobTitle.Location = new System.Drawing.Point(10, 15);
            this.lblJobTitle.AutoSize = true;
            this.lblJobTitle.ForeColor = System.Drawing.Color.White;
            this.lblJobTitle.Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);
            this.panelSidebar.Controls.Add(this.lblJobTitle);

            this.btnJob1.Text = "✔ Backup Principal";
            this.btnJob1.Location = new System.Drawing.Point(0, 50);
            this.btnJob1.Size = new System.Drawing.Size(200, 45);
            this.btnJob1.BackColor = System.Drawing.Color.FromArgb(50, 60, 70);
            this.btnJob1.ForeColor = System.Drawing.Color.White;
            this.btnJob1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJob1.FlatAppearance.BorderSize = 0;
            this.panelSidebar.Controls.Add(this.btnJob1);

            // Center
            this.panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCenter.AutoScroll = true;
            this.panelCenter.Padding = new System.Windows.Forms.Padding(20);
            this.mainLayout.Controls.Add(this.panelCenter, 1, 0);

            // Add Cards to Panel Center (Raw)
            this.panelCenter.Controls.Add(this.cardConn);
            this.panelCenter.Controls.Add(this.cardDBs);
            this.panelCenter.Controls.Add(this.cardDest);
            this.panelCenter.Controls.Add(this.cardSched);
            this.panelCenter.Controls.Add(this.cardEmail);
            this.panelCenter.Controls.Add(this.btnSaveAll);

            // Save Button
            this.btnSaveAll.Text = "💾 GUARDAR TODO";
            this.btnSaveAll.Height = 40;
            this.btnSaveAll.Width = 300;
            this.btnSaveAll.BackColor = System.Drawing.Color.Green;
            this.btnSaveAll.ForeColor = System.Drawing.Color.White;
            this.btnSaveAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // Right Panel
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.mainLayout.Controls.Add(this.panelRight, 2, 0);

            this.btnRunNow.Text = "▶ RUN NOW";
            this.btnRunNow.Location = new System.Drawing.Point(20, 15);
            this.btnRunNow.Size = new System.Drawing.Size(210, 40);
            this.btnRunNow.BackColor = System.Drawing.Color.White;
            this.btnRunNow.ForeColor = System.Drawing.Color.Green;
            this.btnRunNow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.panelRight.Controls.Add(this.btnRunNow);

            this.lblHistTitle.Text = "History & Logs";
            this.lblHistTitle.Location = new System.Drawing.Point(20, 70);
            this.lblHistTitle.AutoSize = true;
            this.panelRight.Controls.Add(this.lblHistTitle);

            this.rtbHistory.Location = new System.Drawing.Point(20, 95);
            this.rtbHistory.Size = new System.Drawing.Size(210, 500);
            this.rtbHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbHistory.BackColor = System.Drawing.Color.White;
            this.rtbHistory.ReadOnly = true;
            this.panelRight.Controls.Add(this.rtbHistory);

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.FlowLayoutPanel panelCenter;
        private System.Windows.Forms.Panel panelRight;
        
        private System.Windows.Forms.Label lblJobTitle;
        private System.Windows.Forms.Button btnJob1;

        // Cards & Controls exposed to CodeBehind
        public DashboardCard cardConn;
        public ConnectionControl ctrlConn;

        public DashboardCard cardDBs;
        public DbSelectionControl ctrlDBs;

        public DashboardCard cardDest;

        public DashboardCard cardSched;
        public ScheduleControl ctrlSched;

        public DashboardCard cardEmail;
        public EmailControl ctrlEmail;

        public System.Windows.Forms.Button btnSaveAll;

        public System.Windows.Forms.Button btnRunNow;
        public System.Windows.Forms.Label lblHistTitle;
        public System.Windows.Forms.RichTextBox rtbHistory;
    }
}
