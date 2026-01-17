using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms
{
    public class JobProgressForm : Form
    {
        public RichTextBox RtbLog;
        public Label LblStatus;
        public Label LblDuration;
        private DateTime _startTime;
        private System.Windows.Forms.Timer _timer;
        private Button _btnClose;
        private ProgressBar _progressBar;

        public JobProgressForm(string jobName)
        {
            this.Text = "Job Log";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; // Reverted as requested
            this.MaximizeBox = false; // Reverted as requested

            // 1. ADD HEADER (Dock Top)
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            this.Controls.Add(pnlHeader);

            // 2. ADD LOG (Dock Fill)
            // 2. ADD LOG CONTAINER (Dock Fill)
            // Use a container panel to enforce separation from Header
            Panel pnlLogContainer = new Panel 
            { 
                Dock = DockStyle.Fill, 
                BackColor = Color.White,
                Padding = new Padding(10, 85, 10, 10) // Top Padding > Header Height (80)
            };
            this.Controls.Add(pnlLogContainer);
            
            // Log Area (Dock Fill inside Container)
            RtbLog = new RichTextBox 
            { 
                Dock = DockStyle.Fill, 
                Font = new Font("Consolas", 10), 
                ReadOnly = true, 
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            pnlLogContainer.Controls.Add(RtbLog);
            
            // Z-Order Protection:
            // Ensure Container is BEHIND Header visually if overlap happens, 
            // but Padding ensures Text is visible.
            pnlHeader.BringToFront(); 
            pnlLogContainer.SendToBack(); 
            Label lblTitle = new Label
            { 
                Text = $"Log of {jobName}", 
                Font = new Font("Segoe UI", 12, FontStyle.Bold), 
                Location = new Point(10, 10), 
                AutoSize = true 
            };
            pnlHeader.Controls.Add(lblTitle);

            // Cancel/Close Button
            _btnClose = new Button 
            { 
                Text = "Cancel", 
                Location = new Point(this.Width - 100, 20),
                Enabled = false // Initially disabled until complete or user cancels logic impl
            };
            pnlHeader.Controls.Add(_btnClose);

            // Status Info
            LblStatus = new Label { Text = "Job Status: Running", Location = new Point(10, 40), AutoSize = true, Font = new Font("Segoe UI", 9) };
            pnlHeader.Controls.Add(LblStatus);

            LblDuration = new Label { Text = "Duration: 00:00:00", Location = new Point(10, 60), AutoSize = true, Font = new Font("Segoe UI", 9) };
            pnlHeader.Controls.Add(LblDuration);

            // Log Area
            // RtbLog successfully moved to container above.
            // Removing redundant block.

            // Progress Indicator
            _progressBar = new ProgressBar
            {
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 30,
                Location = new Point(150, 60),
                Size = new Size(200, 15),
                Visible = true
            };
            pnlHeader.Controls.Add(_progressBar);

            // Timer for duration
            _startTime = DateTime.Now;
            _timer = new System.Windows.Forms.Timer { Interval = 1000 };
            _timer.Tick += (s, e) => {
                var span = DateTime.Now - _startTime;
                LblDuration.Text = $"Duration: {span:hh\\:mm\\:ss}";
            };
            _timer.Start();
        }

        public void AppendLog(string text)
        {
            if (this.IsDisposed || (RtbLog != null && RtbLog.IsDisposed)) return;

            if (this.InvokeRequired)
            {
                try
                {
                    this.Invoke(new Action<string>(AppendLog), text);
                }
                catch (ObjectDisposedException) { /* Ignored: Window closed mid-log */ }
                return;
            }

            if (RtbLog != null && !RtbLog.IsDisposed)
            {
                RtbLog.AppendText(text + Environment.NewLine);
                RtbLog.ScrollToCaret();
            }
        }

        public void SetComplete(bool success)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<bool>(SetComplete), success);
                return;
            }

            _timer.Stop();
            _progressBar.Style = ProgressBarStyle.Blocks; // Stop animation
            _progressBar.Visible = false;
            
            LblStatus.Text = success ? "Job Status: Success" : "Job Status: Completed with Errors";
            LblStatus.ForeColor = success ? Color.Green : Color.Red;
            _btnClose.Text = "Close";
            _btnClose.Enabled = true;
            _btnClose.Click += (s, e) => this.Close();
        }
    }
}
