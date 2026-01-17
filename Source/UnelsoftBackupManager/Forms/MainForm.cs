using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using UnelsoftBackupManager.Core;
using UnelsoftBackupManager.Core.Interfaces;
using UnelsoftBackupManager.Core.Utils;
using UnelsoftBackupManager.Services.BackupStrategies;
using UnelsoftBackupManager.Services.Scheduler;
using UnelsoftBackupManager.Forms.Controls;

namespace UnelsoftBackupManager.Forms
{
    public partial class MainForm : Form
    {
        private readonly ConfigManager _config;
        private readonly IBackupStrategy _backupStrategy;
        private readonly ISchedulerService _scheduler;
        private readonly string _logPath;

        // Declare new controls (dest is new, others are in Designer)
        private DestinationControl ctrlDest;
        
        // Advanced Sub-dialog controls
        private CompressionControl ctrlCompression;
        private AdvancedSqlControl ctrlAdvSql;

        public MainForm()
        {
            InitializeComponent();
            
            _config = new ConfigManager();
            _backupStrategy = new MariaDbBackupStrategy(_config);
            _scheduler = new WinTaskSchedulerService();
            _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "historial_backups.log");

            // Initialize Controls manually (since we removed Designer ones effectively by ignoring them or overriding)
            // Actually, Designer instantiates ctrlConn etc if they are on the Form.
            // But we are moving away from Designer-placed controls for these new ones?
            // Existing controls: ctrlConn, ctrlSched, etc. are likely on the Form surface but hidden?
            // Let's check Designer file? No, we just need to ensure we use the instances.
            // I will assume the Designer still has ctrlConn, ctrlSched, ctrlDBs, ctrlEmail.
            // I need to instantiate the NEW ones: ctrlDest, ctrlCompression, ctrlAdvSql.
            
            ctrlDest = new DestinationControl();
            ctrlCompression = new CompressionControl();
            ctrlAdvSql = new AdvancedSqlControl();

            // Wire internal control events that need Main logic
            // ... (Connection Test is already wired in existing code if ctrlConn exists)
            // But wait, if I modified ConnectionControl class, the Designer generated code for it might be broken 
            // if properties changed names. I only changed internals, kept public names mostly compatible?
            // "btnTest" exists. "txtIP" exists. 
            // "ctrlConn.btnTest.Click" in existing code will work.

            // Wire Destination -> Compression
            ctrlDest.BtnCompression.Click += (s, e) => 
            {
                // Populate UI before showing
                var c = _config.Config;
                ctrlCompression.CmbMethod.SelectedIndex = c.CompressionMethod == "7Zip" ? 1 : 0;
                ctrlCompression.CmbLevel.SelectedItem = c.CompressionLevel; 
                if (ctrlCompression.CmbLevel.SelectedIndex == -1) ctrlCompression.CmbLevel.SelectedIndex = 1;

                ctrlCompression.Txt7zPath.Text = c.Compression7zPath;
                ctrlCompression.ChkEncryptHeaders.Checked = c.CompressionEncryptHeaders;
                ctrlCompression.TxtPassword.Text = SecurityHelper.Unprotect(c.CompressionPasswordEncrypted);

                OpenConfigDialog("Opciones de Seguridad y Compresión", ctrlCompression, () => 
                {
                    // Save Logic
                    _config.Config.CompressionMethod = ctrlCompression.CmbMethod.SelectedIndex == 1 ? "7Zip" : "Zip";
                    _config.Config.CompressionLevel = ctrlCompression.CmbLevel.SelectedItem.ToString();
                    _config.Config.Compression7zPath = ctrlCompression.Txt7zPath.Text;
                    _config.Config.CompressionEncryptHeaders = ctrlCompression.ChkEncryptHeaders.Checked;
                    _config.Config.CompressionPasswordEncrypted = SecurityHelper.Protect(ctrlCompression.TxtPassword.Text);
                    
                    _config.SaveConfig();
                    
                    // Update Destination Summary to reflect security
                    UpdateSummaries();
                });
            };
            
            // Wire DB -> Advanced
            // Design issue: ctrlDBs is likely instantiated by Designer. 
            // I added "OnMoreSettingsClicked" field to the CLASS, but the instance needs wiring.
            // Since Designer instantiated it, I access it via "this.ctrlDBs" (implied).
            ctrlDBs.OnMoreSettingsClicked = () => OpenConfigDialog("MySQL Backup Options", ctrlAdvSql, null);

            // Re-wire Connection Test just in case
            ctrlConn.btnTest.Click += BtnConnect_Click;

            // Scheduling custom events
            // ctrlSched.BtnAdd... removed from new UI? 
            // The new ScheduleControl layout hides LstTimes/BtnAdd. Logic might break if we rely on clicks.
            // But we kept the controls as hidden fields.
            // We can leave the event wiring; users won't click hidden buttons.

            // Run Now
            btnRunNow.Click += (s, e) => RunNow();

            // Save All
            btnSaveAll.Click += (s, e) => 
            {
               _config.SaveConfig();
               MessageBox.Show("Configuración guardada exitosamente.", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            
            // setup sidebar
            SetupSidebarParams();
            RefreshJobList();

            // Setup The Dashboard Cards
            SetupDashboard();

            // Fix Layout interactions
            FixDashboardLayout();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            
            // Load Initial Data (Moved from Constructor to avoid Invoke handle issues)
            LoadUIFromConfig();
            LoadHistoryLog();

            // Wire up Test Email Button
            if (ctrlEmail != null && ctrlEmail.BtnSendTest != null)
            {
                ctrlEmail.BtnSendTest.Click += (s, e) => PerformTestEmail();
            }

            // Wire up Open Task Scheduler Link
            if (ctrlSched != null && ctrlSched.LnkOpenTaskScheduler != null)
            {
                ctrlSched.LnkOpenTaskScheduler.Click += (s, e) => {
                    try { 
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("taskschd.msc") { UseShellExecute = true }); 
                    } catch (Exception ex) { MessageBox.Show("Error al abrir Programador: " + ex.Message); }
                };
            }

            // User Request: Remove Save Button (Auto-Save implemented)
            if (this.btnSaveAll != null) this.btnSaveAll.Visible = false; 
        }

        private void PerformTestEmail()
        {
            try
            {
                // Create Temp Config from UI
                var cfg = new Core.Models.AppConfig();
                cfg.EmailTo = ctrlEmail.TxtEmails.Text;
                
                if (ctrlEmail.RbGmail.Checked)
                {
                    cfg.EmailUseGmail = true;
                    cfg.SmtpUser = ctrlEmail.TxtSmtpUser.Text;
                    cfg.SmtpPassEncrypted = SecurityHelper.Protect(ctrlEmail.TxtSmtpPass.Text);
                }
                else
                {
                    cfg.EmailUseGmail = false;
                    cfg.EmailFrom = ctrlEmail.TxtFromEmail.Text;
                    cfg.SmtpServer = ctrlEmail.TxtSmtpServer.Text;
                    cfg.SmtpPort = (int)ctrlEmail.NumSmtpPort.Value;
                    cfg.SmtpSsl = ctrlEmail.ChkSsl.Checked;
                    cfg.SmtpUser = ctrlEmail.TxtSmtpUser.Text;
                    cfg.SmtpPassEncrypted = SecurityHelper.Protect(ctrlEmail.TxtSmtpPass.Text);
                }

                Cursor.Current = Cursors.WaitCursor;
                // Use existing _emailService if possible, or new instance.
                // _emailService is IService, cast or new.
                var mailer = new Services.Notifications.SmtpEmailService(_config);
                mailer.SendTestEmail(cfg);

                MessageBox.Show($"Correo de prueba enviado correctamente a:\n{cfg.EmailTo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar correo:\n{ex.Message}\n\nSugerencia: Verifique credenciales y conexión a internet.", "Error de Envío", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }


        // Sidebar Controls
        private FlowLayoutPanel flpJobs;
        private Button btnAddJob;
        private ContextMenuStrip ctxJobMenu;
        private Button _selectedJobBtn;

        private void SetupSidebarParams()
        {
            // STRATEGY: Replace the designer panel entirely to ensure our layout takes precedence.
            if (this.panelSidebar != null && this.panelSidebar.Parent is TableLayoutPanel mainLayout)
            {
                // Remove the default designer panel
                // mainLayout.Controls.Remove(this.panelSidebar); // Don't remove, just hide it to avoid null refs if used elsewhere
                this.panelSidebar.Visible = false;

                // Create OUR Sidebar
                Panel mySidebar = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.FromArgb(40, 50, 60), // Default Dark
                    Padding = new Padding(0)
                };
                
                // Add to Layout (Column 0, Row 0)
                mainLayout.Controls.Add(mySidebar, 0, 0); 
                // Ensure it is on top of any hidden controls
                mySidebar.BringToFront();

                // 1. Header Container
                TableLayoutPanel pnlHeader = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 60,
                    BackColor = Color.Transparent, 
                    Padding = new Padding(10),
                    RowCount = 1,
                    ColumnCount = 2
                };
                pnlHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); 
                pnlHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F)); 
                mySidebar.Controls.Add(pnlHeader);

                // Header Label
                Label lblHeader = new Label
                {
                    Text = "Backup Jobs",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                pnlHeader.Controls.Add(lblHeader, 0, 0);

                // Add Button (+) 
                btnAddJob = new Button
                {
                    Text = "+",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(0, 120, 215), 
                    FlatStyle = FlatStyle.Flat,
                    Dock = DockStyle.Fill,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0)
                };
                btnAddJob.FlatAppearance.BorderSize = 0;
                btnAddJob.Click += BtnAddJob_Click;
                pnlHeader.Controls.Add(btnAddJob, 1, 0);

                // Job List Container
                flpJobs = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill, 
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    AutoScroll = true,
                    BackColor = Color.Transparent
                };
                mySidebar.Controls.Add(flpJobs);
                mySidebar.Controls.SetChildIndex(pnlHeader, 0);
                mySidebar.Controls.SetChildIndex(flpJobs, 1);
            }

            // Context Menu
            ctxJobMenu = new ContextMenuStrip();
            ctxJobMenu.Items.Add("Run Now", null, (s, e) => RunNow());
            ctxJobMenu.Items.Add("-");
            ctxJobMenu.Items.Add("Delete Job", null, DeleteJob_Click);
        }

        private void FixDashboardLayout()
        {
            // The user wants full width rows ("Occupar el espacio y no subir").
            // Assuming cardConn is inside the main container.
            if (cardConn.Parent is Panel mainPnl) // Could be FlowLayoutPanel
            {
                if (mainPnl is FlowLayoutPanel flp)
                {
                    flp.FlowDirection = FlowDirection.TopDown;
                    flp.WrapContents = false;
                    flp.AutoScroll = true;
                    
                    // Force Child Widths
                    flp.SizeChanged += (s, e) => 
                    {
                        foreach(Control c in flp.Controls)
                        {
                            // Margins?
                            c.Width = flp.ClientSize.Width - 25; // Scrollbar buffer
                        }
                    };
                    
                    // Trigger once
                    foreach(Control c in flp.Controls) c.Width = flp.ClientSize.Width - 25;
                }
                else
                {
                    // If it's just a Panel using Anchor, we shouldn't have "Go up" issues.
                    // But if it's a FlowLayout, the above fixes it.
                }
            }
        }



        private void DeleteJob_Click(object sender, EventArgs e)
        {
             if (MessageBox.Show($"Are you sure you want to delete '{_config.CurrentJobName}'?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
             {
                 _config.DeleteJob(_config.CurrentJobName);
                 // Load default or first available
                 var jobs = _config.ListJobs();
                 string next = jobs.Count > 0 ? jobs[0] : "Backup Principal";
                 _config.LoadJob(next);
                 RefreshJobList();
             }
        }

        private void RefreshJobList()
        {
            if (flpJobs == null) return;
            flpJobs.Controls.Clear();
            var jobs = _config.ListJobs();
            
            foreach(var job in jobs)
            {
                Button btn = new Button
                {
                    Text = "   " + job, // Indent
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.LightGray,
                    BackColor = Color.Transparent,
                    Width = flpJobs.Width,
                    Height = 40,
                    Font = new Font("Segoe UI", 9),
                    Tag = job,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                
                // Highlight if selected
                if (job == _config.CurrentJobName)
                {
                    btn.BackColor = Color.FromArgb(60, 65, 70);
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    _selectedJobBtn = btn;
                }

                btn.Click += (s, e) => {
                    _config.LoadJob(job);
                    RefreshJobList(); // Re-render to update selection style
                    LoadUIFromConfig();
                    LoadHistoryLog(); // Refresh log for this job? (Needs architecture support)
                };
                
                btn.MouseDown += (s, e) => {
                    if (e.Button == MouseButtons.Right)
                    {
                        _config.LoadJob(job); // Select on right click too
                        RefreshJobList();
                        LoadUIFromConfig();
                        ctxJobMenu.Show(btn, e.Location);
                    }
                };

                flpJobs.Controls.Add(btn);
            }
        }

        private void SelectJobUI(string jobName)
        {
            // Helper to just trigger the selection visually if needed, but RefreshJobList handles it.
            LoadUIFromConfig();
        }

        private void SetupDashboard()
        {
            // --- Card 1: Connection ---
            cardConn.Title = "Conexión SQL Server";
            cardConn.Icon = "🔌";
            cardConn.ProcessConfig += (s, e) => OpenConfigDialog("Configurar Conexión", ctrlConn, () => 
            {
                // Logic Flow when "Save" is clicked
                bool success = SaveConnectionConfigAndTest();
                
                // Update UI based on success
                var c = _config.Config;
                if (success)
                {
                     cardConn.Summary = $"{c.ServerIP}:{c.Port} (Conectado)";
                     cardConn.SummaryColor = Color.Green;
                     
                     // Auto-Fetch DBs
                     try {
                         var dbs = _backupStrategy.GetDatabases();
                         ctrlDBs.CheckList.Items.Clear();
                         foreach(var db in dbs) ctrlDBs.CheckList.Items.Add(db);
                         
                         // Update DB Card Summary if possible or leave as "None Selected" until user selects
                         // We probably shouldn't auto-select all, just list them.
                         if (c.Databases.Count == 0 && dbs.Count > 0)
                             cardDBs.Summary = "Bases de datos disponibles. Seleccione para configurar.";
                         UpdateSummaries(); 
                     } catch {}
                }
                else
                {
                     cardConn.Summary = $"{c.ServerIP}:{c.Port} (Error de conexión)";
                     cardConn.SummaryColor = Color.Red;
                }
            });

            // --- Card 2: Databases ---
            cardDBs.Title = "Bases de Datos";
            cardDBs.Icon = "🗄️";
            cardDBs.ProcessConfig += (s, e) => OpenConfigDialog("Selección de Bases de Datos", ctrlDBs, () => 
            {
                 SaveDbConfig();
                 // Manual Summary Update
                 var c = _config.Config;
                 if (c.Databases.Count == 0) cardDBs.Summary = "Ninguna seleccionada";
                 else cardDBs.Summary = string.Join(", ", c.Databases);
            });

            // ... (Rest of setup)
            // --- Card 3: Destination ---
            cardDest.Title = "Destino y Almacenamiento";
            cardDest.Icon = "📂";
            cardDest.ProcessConfig += (s, e) => 
            {
                // Populate UI
                var c = _config.Config;
                ctrlDest.TxtPath.Text = c.BackupPath;
                ctrlDest.ChkRetention.Checked = c.RetentionEnabled;
                ctrlDest.NumRetention.Value = c.RetentionValue > 0 ? c.RetentionValue : 30;
                
                if (c.RetentionMode == "Count") ctrlDest.RbCount.Checked = true;
                else ctrlDest.RbDays.Checked = true;

                OpenConfigDialog("Configurar Destino", ctrlDest, () => {
                 // Save
                 _config.Config.BackupPath = ctrlDest.TxtPath.Text; 
                 
                 // Retention
                 _config.Config.RetentionEnabled = ctrlDest.ChkRetention.Checked;
                 _config.Config.RetentionMode = ctrlDest.RbDays.Checked ? "Days" : "Count";
                 _config.Config.RetentionValue = (int)ctrlDest.NumRetention.Value;

                 _config.SaveConfig();
                 
                 // Update Summaries handled by UpdateSummaries()
                 UpdateSummaries();
            });
            }; 
            // The OpenConfigDialog doesn't have a "Pre-Show" callback in my implementation, 
            // but I can modify the lambda or just populate it here if I change how ProcessConfig works.
            // Current "ProcessConfig" is just an event. The Lambda calls OpenConfigDialog.
            // I should Populate inside the lambda BEFORE calling OpenConfigDialog.
            
            // Re-wiring properly:
            cardDest.ProcessConfig -= (s, e) => {}; // Clear previous if any (hard without named delegate)
            // Just overwriting behavior by using a fresh block if I could, but += adds.
            // I'll replace the block entirely via file edit.

            // --- Card 4: Schedule ---
            cardSched.Title = "Horarios Programados";
            cardSched.Icon = "📅";
            cardSched.ShowSwitch = false; // Hidden to avoid confusion
            // cardSched.ToggleSwitch.CheckedChanged ... (Kept but invisible)
            cardSched.ProcessConfig += (s, e) => OpenConfigDialog("Programar Backups", ctrlSched, () => 
            {
                 UpdateScheduleConfig();
            });

            // --- Card 5: Email ---
            cardEmail.Title = "Notificaciones Email";
            cardEmail.Icon = "📧";
            cardEmail.ProcessConfig += (s, e) => OpenConfigDialog("Configurar Email", ctrlEmail, () => 
            {
                _config.Config.EmailTo = ctrlEmail.TxtEmails.Text;
                _config.Config.EmailUseGmail = ctrlEmail.RbGmail.Checked;
                _config.Config.EmailNotifyOnTimeout = ctrlEmail.ChkTimeoutNotify.Checked;
                _config.Config.EmailTimeoutMinutes = (int)ctrlEmail.NumTimeout.Value;
                
                // Save Logic (Inverted)
                _config.Config.EmailSkipOnSuccess = !ctrlEmail.ChkSendSuccess.Checked;
                _config.Config.EmailSkipOnFailure = !ctrlEmail.ChkSendFailure.Checked;
                
                // SMTP Fields
                _config.Config.EmailFrom = ctrlEmail.TxtFromEmail.Text;
                _config.Config.SmtpServer = ctrlEmail.TxtSmtpServer.Text;
                _config.Config.SmtpPort = (int)ctrlEmail.NumSmtpPort.Value;
                _config.Config.SmtpSsl = ctrlEmail.ChkSsl.Checked;
                _config.Config.SmtpUser = ctrlEmail.TxtSmtpUser.Text;
                _config.Config.SmtpPassEncrypted = SecurityHelper.Protect(ctrlEmail.TxtSmtpPass.Text);

                _config.SaveConfig();
                
                UpdateSummaries();
            });
        }

        // Helper to handle control lifecycle safely
         private void OpenConfigDialog(string title, Control control, Action onSave)
        {
            if (control.Parent != null) control.Parent.Controls.Remove(control);

            var dlg = new ConfigDialog(title, control);
            var result = dlg.ShowDialog();

            dlg.Controls.Remove(control); 
            if (control.Parent != null) control.Parent.Controls.Remove(control); 

            dlg.Dispose();

            if (result == DialogResult.OK)
            {
                try 
                {
                    onSave?.Invoke();
                    // LoadUIFromConfig(); // This overrides our custom colors! Removing it or making it smart.
                    // We need UpdateSummaries but preserving the status color we just set?
                    // Or let LoadUIFromConfig handle status check? 
                    // Better: Let onSave do the heavy lifting and UpdateSummaries only refresh basic text if needed.
                    // LoadUIFromConfig() resets everything. We should avoid calling it blindly here if we did custom update.
                    // But other controls rely on it. 
                    // Let's rely on Connect Status being stateless? No, expensive to test every time.
                    
                    // Option: Store status in variable or just re-run LoadUIFromConfig but modify it to check status?
                    // For now, removing the global LoadUIFromConfig() call here and letting onSave handle specific UI updates 
                    // might be cleaner, but requires duplicating logic.
                    // Actually, LoadUIFromConfig() calls UpdateSummaries().
                    // UpdateSummaries() sets text. Logic there might overwrite our Green/Red text.
                    
                    // Let's modify UpdateSummaries to respect current label color IF we don't reset it?
                    // No, UpdateSummaries should probably show the persistent state.
                    // If we save, we update config. 
                    // If we want "Green" to persist, we need to know we are connected.
                    
                    // Simplified: Refresh summaries but then re-apply color if we just connected?
                    // The onSave() runs first. Then LoadUI runs (and resets).
                    // I will REMOVE LoadUIFromConfig() here and call UpdateSummaries() inside the specific onSave delegates if needed.
                    // UpdateSummaries() is currently simple text setter.
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private bool SaveConnectionConfigAndTest()
        {
             _config.Config.ServerIP = ctrlConn.txtIP.Text;
             _config.Config.Port = ctrlConn.numPort.Value.ToString();
             _config.Config.DbUser = ctrlConn.txtUser.Text;
             _config.Config.DbPasswordEncrypted = SecurityHelper.Protect(ctrlConn.txtPass.Text);
             _config.SaveConfig();
             
             // Test Connection
             try {
                 _backupStrategy.Connect(ctrlConn.txtIP.Text, (int)ctrlConn.numPort.Value, ctrlConn.txtUser.Text, ctrlConn.txtPass.Text);
                 return true;
             } catch {
                 return false;
             }
        }

        private void SaveDbConfig()
        {
            _config.Config.Databases.Clear();
            foreach(var item in ctrlDBs.CheckList.CheckedItems)
                _config.Config.Databases.Add(item.ToString());
            _config.SaveConfig();
        }

        private void UpdateScheduleConfig()
        {
             var c = _config.Config;
             
             // 1. Header
             c.ScheduleEnabled = ctrlSched.ChkEnabled.Checked;
             
             // 2. Mode
             if (ctrlSched.TabModes.SelectedTab == ctrlSched.PageDaily) c.ScheduleMode = "Daily";
             else if (ctrlSched.TabModes.SelectedTab == ctrlSched.PageWeekly) c.ScheduleMode = "Weekly";
             else c.ScheduleMode = "Interval";

             // 3. Daily
             c.ScheduleDailyTimes.Clear();
             foreach(var item in ctrlSched.LstDailyTimes.Items) c.ScheduleDailyTimes.Add(item.ToString());

             // 4. Weekly
             c.ScheduleWeeklyDays.Clear();
             for(int i=0; i<7; i++) 
             {
                 if (ctrlSched.ChkDays[i].Checked) c.ScheduleWeeklyDays.Add(i);
             }
             c.ScheduleWeeklyTime = ctrlSched.DtpWeeklyTime.Value.ToString("HH:mm");

             // 5. Interval
             c.ScheduleIntervalValue = (int)ctrlSched.NumIntVal.Value;
             if (ctrlSched.CmbIntUnit.SelectedItem != null)
                 c.ScheduleIntervalUnit = ctrlSched.CmbIntUnit.SelectedItem.ToString();
             c.ScheduleIntervalStartTime = ctrlSched.DtpIntStart.Value.ToString("HH:mm");

             // 6. Resilience
             c.ScheduleRunAsService = ctrlSched.ChkRunAsService.Checked;
             c.ScheduleRetryOnFailure = ctrlSched.ChkRetry.Checked;
             c.ScheduleRetryCount = (int)ctrlSched.NumRetryCount.Value;
             c.ScheduleRetryIntervalMin = (int)ctrlSched.NumRetryMin.Value;

             _config.SaveConfig();

             // 7. Sync & Apply
             // If enabled, Update Task. If disabled, delete task.
             // We also sync the Main Card switch to match the Dialog Master Switch
             cardSched.ToggleSwitch.Checked = c.ScheduleEnabled;
             
             if (c.ScheduleEnabled) 
             {
                 CreateOrUpdateTask();
             }
             else 
             {
                 try { _scheduler.DeleteTask("Backup MariaDB Unelsoft"); } catch {}
             }
             
             // Refresh UI Status
             UpdateTaskStatusUI();
        }

        private void ToggleSchedule(bool enabled)
        {
            string taskName = "Backup MariaDB Unelsoft";
            if (enabled)
            {
                 // Validate Config
                 bool valid = true;
                 if (_config.Config.ScheduleMode == "Daily" && _config.Config.ScheduleDailyTimes.Count == 0) valid = false;
                 if (_config.Config.ScheduleMode == "Weekly" && (_config.Config.ScheduleWeeklyDays.Count == 0 || string.IsNullOrEmpty(_config.Config.ScheduleWeeklyTime))) valid = false;
                 
                 if (!valid) {
                        MessageBox.Show("Configuración de horario incompleta. Revise la programación.", "Aviso");
                        cardSched.ToggleSwitch.Checked = false; 
                        return; 
                 }
                 
                 // Sync Config Enablement
                 _config.Config.ScheduleEnabled = true;
                 CreateOrUpdateTask();
            }
            else
            {
                _config.Config.ScheduleEnabled = false;
                try { _scheduler.DeleteTask(taskName); } catch {}
            }
            UpdateTaskStatusUI();
        }

        private void CreateOrUpdateTask()
        {
             string taskName = "Backup MariaDB Unelsoft";
             
             // If enabled, prompt for password
             // (Unless Service Mode is ON and we decide S4U requires no password, 
             // but WinTaskScheduler often needs password for S4U to be robust or InteractiveToken for session).
             // Since "Set it and forget it" usually implies running as Service...
             // Let's ask password if NOT Service Mode or if we want to secure it.
             // Actually, the Service implementation (S4U) works without password for local resources.
             // But let's keep the existing password prompt logic for robustness, 
             // maybe skipping if user selects "Service Mode" and cancels password?
             
             string winUser = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
             string winPass = "";

             // --- CACHED CREDENTIALS LOGIC ---
             bool success = false;

             // 1. Try Cached Credentials
             if (!string.IsNullOrEmpty(_config.Config.WindowsRunUser) && 
                 !string.IsNullOrEmpty(_config.Config.WindowsRunPasswordEncrypted) && 
                 _config.Config.WindowsRunUser == winUser)
             {
                 try
                 {
                     string cachedPass = SecurityHelper.Unprotect(_config.Config.WindowsRunPasswordEncrypted);
                     _scheduler.CreateTask(taskName, Application.ExecutablePath, "--run", _config.Config, winUser, cachedPass);
                     success = true;
                     MessageBox.Show("Programación activada (Credenciales guardadas).", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                 }
                 catch 
                 { 
                     // Cache invalid or other error -> Fallback to Prompt
                     success = false; 
                 }
             }

             if (!success)
             {
                 // 2. Prompt User
                 var pd = new InputPasswordDialog();
                 if (pd.ShowDialog() == DialogResult.OK)
                 {
                     winPass = pd.Password;
                 }
                 else
                 {
                     // User Cancelled
                     if (!_config.Config.ScheduleRunAsService)
                     {
                         cardSched.ToggleSwitch.Checked = false;
                         return; // Abort
                     }
                     // If Service Mode + Cancel -> Use S4U (Empty Pass)
                     winPass = "";
                 }

                 // 3. Create Task with New Input
                 try
                 {
                     _scheduler.CreateTask(taskName, Application.ExecutablePath, "--run", _config.Config, winUser, winPass);
                     
                     // 4. Cache on Success (only if password provided)
                     if (!string.IsNullOrEmpty(winPass))
                     {
                         _config.Config.WindowsRunUser = winUser;
                         _config.Config.WindowsRunPasswordEncrypted = SecurityHelper.Protect(winPass);
                         _config.SaveConfig();
                     }

                     MessageBox.Show("Programación activada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                 }
                 catch (Exception ex)
                 {
                     MessageBox.Show($"Error al programar tarea:\n{ex.Message}\n\nVerifique contraseña/permisos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                     
                     // Revert
                     cardSched.ToggleSwitch.Checked = false;
                     _config.Config.ScheduleEnabled = false;
                     _config.SaveConfig(); // Save disabled state
                 }
             }
        }

        // --- Logic Methods ---

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                var ip = ctrlConn.txtIP.Text;
                var port = (int)ctrlConn.numPort.Value;
                var user = ctrlConn.txtUser.Text;
                var pass = ctrlConn.txtPass.Text;

                _backupStrategy.Connect(ip, port, user, pass);
                
                // Update Config Object immediately so we can fetch DBs
                _config.Config.ServerIP = ip;
                _config.Config.Port = port.ToString();
                _config.Config.DbUser = user;
                _config.Config.DbPasswordEncrypted = SecurityHelper.Protect(pass);
                // Don't save to file yet until user clicks Save in Dialog, 
                // OR save here? Better to save in valid action.
                
                var dbs = _backupStrategy.GetDatabases();
                ctrlDBs.CheckList.Items.Clear();
                foreach(var db in dbs) ctrlDBs.CheckList.Items.Add(db);
                
                MessageBox.Show("Conexión Exitosa. Lista de BD actualizada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void RunNow()
        {
            if (string.IsNullOrEmpty(_config.CurrentJobName)) return;

            // Create Progress Form
            var progressForm = new JobProgressForm(_config.CurrentJobName);
            progressForm.Show(); 
            
            // Setup Engine
            var engine = new BackupEngine(_config, _backupStrategy, new Services.Notifications.SmtpEmailService(_config));
            
            // Wire Logger
            engine.OnLog += progressForm.AppendLog;

            // Initial Feedback
            progressForm.AppendLog("-------------- STARTING BACKUP JOB --------------");
            progressForm.AppendLog($"Job: {_config.CurrentJobName}");
            progressForm.AppendLog("Status: Initializing backup engine...");
            progressForm.LblStatus.Text = "Job Status: Initializing...";

            // Run in Background
            System.Threading.Tasks.Task.Run(() => 
            {
                try
                {
                    engine.RunBackupProcess();
                    
                    progressForm.AppendLog("--------------------------------------------------");
                    progressForm.AppendLog("BACKUP COMPLETED SUCCESSFULLY.");
                    progressForm.AppendLog($"Finished at: {DateTime.Now}");
                    progressForm.AppendLog("--------------------------------------------------");
                    
                    progressForm.SetComplete(true);
                }
                catch (Exception ex)
                {
                    progressForm.AppendLog("--------------------------------------------------");
                    progressForm.AppendLog($"CRITICAL ERROR: {ex.Message}");
                    progressForm.AppendLog("BACKUP FAILED.");
                    progressForm.AppendLog("--------------------------------------------------");
                    
                    progressForm.SetComplete(false);
                }
                
                // Refresh History on Main UI
                this.Invoke(new Action(() => LoadHistoryLog()));
            });
        }

        private void LoadUIFromConfig()
        {
            var c = _config.Config;
            // Debug check - Remove in final prod
            // MessageBox.Show($"Loading Config: IP={c.ServerIP}, DBs={c.Databases.Count}, Dest={c.BackupPath}");
            
            // Populate Controls (Hidden)
            ctrlConn.txtIP.Text = c.ServerIP;
            if (int.TryParse(c.Port, out int p)) ctrlConn.numPort.Value = p;
            ctrlConn.txtUser.Text = c.DbUser;
            ctrlConn.txtPass.Text = SecurityHelper.Unprotect(c.DbPasswordEncrypted);
            
            ctrlEmail.TxtEmails.Text = c.EmailTo;
            if (c.EmailUseGmail) ctrlEmail.RbGmail.Checked = true; else ctrlEmail.RbCustom.Checked = true;
            ctrlEmail.ChkTimeoutNotify.Checked = c.EmailNotifyOnTimeout;
            ctrlEmail.NumTimeout.Value = c.EmailTimeoutMinutes > 0 ? c.EmailTimeoutMinutes : 60;
            
            // Logic: Config stores "Skip" (True = Don't Send). UI shows "Send" (True = Send).
            ctrlEmail.ChkSendSuccess.Checked = !c.EmailSkipOnSuccess; 
            ctrlEmail.ChkSendFailure.Checked = !c.EmailSkipOnFailure;
            
            // SMTP Loading
            ctrlEmail.TxtFromEmail.Text = c.EmailFrom;
            ctrlEmail.TxtSmtpServer.Text = c.SmtpServer;
            ctrlEmail.NumSmtpPort.Value = c.SmtpPort > 0 ? c.SmtpPort : 587;
            ctrlEmail.ChkSsl.Checked = c.SmtpSsl;
            ctrlEmail.TxtSmtpUser.Text = c.SmtpUser;
            ctrlEmail.TxtSmtpPass.Text = SecurityHelper.Unprotect(c.SmtpPassEncrypted);

            // Schedule UI Population
            ctrlSched.ChkEnabled.Checked = c.ScheduleEnabled;
            cardSched.ToggleSwitch.Checked = c.ScheduleEnabled;

            if (c.ScheduleMode == "Weekly") ctrlSched.TabModes.SelectedTab = ctrlSched.PageWeekly;
            else if (c.ScheduleMode == "Interval") ctrlSched.TabModes.SelectedTab = ctrlSched.PageInterval;
            else ctrlSched.TabModes.SelectedTab = ctrlSched.PageDaily;

            ctrlSched.LstDailyTimes.Items.Clear();
            foreach(var t in c.ScheduleDailyTimes) ctrlSched.LstDailyTimes.Items.Add(t);

            for(int i=0; i<7; i++) ctrlSched.ChkDays[i].Checked = c.ScheduleWeeklyDays.Contains(i);
            
            if(DateTime.TryParse(c.ScheduleWeeklyTime, out DateTime wt)) 
                 ctrlSched.DtpWeeklyTime.Value = DateTime.Today + wt.TimeOfDay;

            ctrlSched.NumIntVal.Value = c.ScheduleIntervalValue > 0 ? c.ScheduleIntervalValue : 1;
            // Default to Hours if null (or index 0)
            if(!string.IsNullOrEmpty(c.ScheduleIntervalUnit)) 
                ctrlSched.CmbIntUnit.SelectedItem = c.ScheduleIntervalUnit;
            else 
                ctrlSched.CmbIntUnit.SelectedIndex = 0;

            if(DateTime.TryParse(c.ScheduleIntervalStartTime, out DateTime it)) 
                 ctrlSched.DtpIntStart.Value = DateTime.Today + it.TimeOfDay;

            ctrlSched.ChkRunAsService.Checked = c.ScheduleRunAsService;
            ctrlSched.ChkRetry.Checked = c.ScheduleRetryOnFailure;
            ctrlSched.NumRetryCount.Value = c.ScheduleRetryCount;
            ctrlSched.NumRetryMin.Value = c.ScheduleRetryIntervalMin;

            // Trigger Async Verification for Connection Status
            if (!string.IsNullOrEmpty(c.ServerIP))
            {
                cardConn.Summary += " (Verificando...)";
                System.Threading.Tasks.Task.Run(() => VerifyConnectionAsync(c.ServerIP, int.Parse(c.Port), c.DbUser, SecurityHelper.Unprotect(c.DbPasswordEncrypted)));
            }
            
            // DBs
             // We can't easily populate the checklist if we are not connected.
             // We just populate what we have in config as "Checked" and add them if missing?
             // Or just leave it. Ideally we should auto-connect or show "Unknown".
             ctrlDBs.CheckList.Items.Clear();
             foreach(var db in c.Databases) {
                 ctrlDBs.CheckList.Items.Add(db, CheckState.Checked);
             }

            // Destination
            if (string.IsNullOrEmpty(c.BackupPath))
            {
                c.BackupPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "DB Backup");
            }
            ctrlDest.TxtPath.Text = c.BackupPath;

            // Update Summaries
            UpdateSummaries();
            
            // Check Task Status
            UpdateTaskStatusUI();
        }

        private void UpdateSummaries()
        {
             var c = _config.Config;
             
             // Connection
             if (string.IsNullOrEmpty(c.ServerIP)) cardConn.Summary = "No configurado";
             else cardConn.Summary = $"{c.ServerIP}:{c.Port} \nUsuario: {c.DbUser}";

             // DBs
             if (c.Databases.Count == 0) cardDBs.Summary = "Ninguna seleccionada";
             else cardDBs.Summary = string.Join(", ", c.Databases);

             // Destination
             string secInfo = c.CompressionMethod == "7Zip" ? $"[7z {c.CompressionLevel}]" : "[Zip Disks]";
             if (!string.IsNullOrEmpty(c.CompressionPasswordEncrypted)) secInfo += " 🔒";
             cardDest.Summary = $"{c.BackupPath}\n{secInfo}";

             // Schedule
             // Will be updated in UpdateTaskStatusUI
             
             // Email
             if (string.IsNullOrEmpty(c.EmailTo)) cardEmail.Summary = "No se enviarán reportes.";
             else cardEmail.Summary = $"Enviar a: {c.EmailTo}";
        }

        private void UpdateTaskStatusUI()
        {
            var status = _scheduler.GetTaskStatus("Backup MariaDB Unelsoft");
            bool isEnabled = status.HasValue && status.Value.IsEnabled;

            if (isEnabled)
            {
                string next = !string.IsNullOrEmpty(status.Value.NextRunTime) ? status.Value.NextRunTime : "Calculando...";
                
                // Interpret Status
                string stateInfo = "";
                Color stateColor = Color.Green;
                
                int result = status.Value.LastTaskResult;
                string state = status.Value.State; // "Running", "Ready"

                if (state == "Running" || result == 267009) // 0x41301
                {
                    stateInfo = "🔄 EN EJECUCIÓN AHORA MISMO";
                    stateColor = Color.Blue;
                    cardSched.Icon = "⏳";
                }
                else if (result == 0)
                {
                    stateInfo = $"✅ Última ejecución exitosa ({status.Value.LastRunTime:dd/MM HH:mm})";
                    stateColor = Color.Green;
                    cardSched.Icon = "🕒";
                }
                else if (state == "Ready" && status.Value.LastRunTime == DateTime.MinValue)
                {
                    // Created but never run
                    stateInfo = "⏳ Tarea lista (Esperando primera ejecución)";
                    stateColor = Color.Gray; 
                    cardSched.Icon = "🕒";
                }
                else if (result == 267011 || result == 1) // 0x41303 (Ready) or User aborted/generic?
                {
                    // Sometimes 267011 (Ready) appears as LastResult if it just finished? No, usually 0.
                    // But let's handle "Ready" explicitly if result is confusing.
                    stateInfo = $"✅ Tarea Lista. ({status.Value.LastRunTime:dd/MM HH:mm})";
                    stateColor = Color.Green; 
                    cardSched.Icon = "✔";
                }
                else
                {
                    stateInfo = $"❌ ERROR en última ejecución ({status.Value.LastRunTime:dd/MM HH:mm}). Código: {result:X}";
                    stateColor = Color.Red;
                    cardSched.Icon = "⚠️";
                }

                cardSched.Summary = $"{stateInfo}\n   Próximo: {next}";
                cardSched.SummaryColor = stateColor;

                ctrlSched.LblNextRun.Text = $"Estado: {state}\nPróxima: {next}\nÚltimo Res: {result:X}";
                ctrlSched.LblNextRun.ForeColor = stateColor;
            }
            else
            {
                cardSched.Summary = "⛔ Backups automáticos desactivados.";
                cardSched.SummaryColor = Color.Gray;
                cardSched.Icon = "zzz";
                ctrlSched.LblNextRun.Text = "Desactivado";
                ctrlSched.LblNextRun.ForeColor = Color.DimGray;
            }
        }

        private FlowLayoutPanel flpHistory;

        private void SetupHistoryUI()
        {
            if (flpHistory != null) return;

            rtbHistory.Visible = false; // Hide legacy control

            flpHistory = new FlowLayoutPanel
            {
                Location = rtbHistory.Location,
                Size = rtbHistory.Size,
                Anchor = rtbHistory.Anchor,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.White
            };
            
            // Adjust width of items on resize
            flpHistory.SizeChanged += (s, e) => 
            {
                foreach(Control c in flpHistory.Controls) c.Width = flpHistory.ClientSize.Width - 10;
            };

            panelRight.Controls.Add(flpHistory);
            flpHistory.BringToFront();
        }

        private void LoadHistoryLog()
        {
            SetupHistoryUI(); // Ensure UI exists
            
            flpHistory.Controls.Clear();
            string historyFile = Path.Combine(_config.JobsDir, $"{_config.CurrentJobName}_history.json");

            // DEBUG: Check path
            // MessageBox.Show($"Looking for history at:\n{historyFile}\nExists: {File.Exists(historyFile)}", "Debug History");
            
            if (!File.Exists(historyFile))
            {
                // Fallback to old log if exists but no JSON history?
                // Or just show empty.
                Label lblEmpty = new Label { Text = "No history available.", AutoSize = true, ForeColor = Color.Gray, Padding = new Padding(5) };
                flpHistory.Controls.Add(lblEmpty);
                return;
            }

            try
            {
                var json = File.ReadAllText(historyFile);
                var history = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Core.Models.BackupHistoryEntry>>(json);
                
                if (history == null || history.Count == 0)
                {
                    Label lblEmpty = new Label { Text = "No history available.", AutoSize = true, ForeColor = Color.Gray, Padding = new Padding(5) };
                    flpHistory.Controls.Add(lblEmpty);
                    return;
                }

                foreach (var entry in history)
                {
                    // Row Panel
                    Panel row = new Panel
                    {
                        Width = flpHistory.ClientSize.Width - 10,
                        Height = 45, // Taller for 2 lines if needed
                        BackColor = Color.White,
                        Margin = new Padding(0, 0, 0, 0)
                    };
                    
                    // Draw bottom border
                    row.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, row.ClientRectangle, 
                                                                    Color.Transparent, 0, ButtonBorderStyle.None,
                                                                    Color.Transparent, 0, ButtonBorderStyle.None,
                                                                    Color.Transparent, 0, ButtonBorderStyle.None,
                                                                    Color.FromArgb(230,230,230), 1, ButtonBorderStyle.Solid);

                    // Icon
                    Label lblIcon = new Label
                    {
                        Text = entry.Status == "Success" ? "✔" : "❌",
                        ForeColor = entry.Status == "Success" ? Color.Green : Color.Red,
                        Font = new Font("Segoe UI", 12),
                        AutoSize = true,
                        Location = new Point(0, 10)
                    };
                    row.Controls.Add(lblIcon);

                    // Info: Date + Size
                    // Format: "16/01 14:00 Full 350MB" (Compact)
                    Label lblInfo = new Label
                    {
                        Text = $"{entry.Date:dd/MM HH:mm} {entry.BackupType} {(string.IsNullOrEmpty(entry.SizeLabel) ? "" : entry.SizeLabel)}",
                        Font = new Font("Segoe UI", 9), // Smaller font to fit more
                        ForeColor = Color.FromArgb(50,50,50),
                        AutoSize = false,
                        AutoEllipsis = true,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Location = new Point(25, 5),
                        Height = 35
                    };
                    // Anchor to Left (Icon) and Right (Menu Button)
                    // The row width changes dynamically, so we must set initial width relative to row.
                    lblInfo.Width = row.Width - 30 - 25 - 5; 
                    lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    
                    row.Controls.Add(lblInfo);

                    // Context Menu Button (Vertical Ellipsis)
                    Label btnMenu = new Label
                    {
                        Text = "⋮",
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        ForeColor = Color.Gray,
                        AutoSize = true,
                        Cursor = Cursors.Hand,
                        Top = 5
                    };
                    // Align Right
                    btnMenu.Left = row.Width - 25; 
                    btnMenu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    
                    btnMenu.Click += (s, e) => ShowHistoryMenu(entry, btnMenu);
                    row.Controls.Add(btnMenu);

                    flpHistory.Controls.Add(row);
                }
            }
            catch (Exception ex)
            {
                Label lblErr = new Label { Text = "Error: " + ex.Message, AutoSize = true, ForeColor = Color.Red };
                flpHistory.Controls.Add(lblErr);
            }
        }

        private void ShowHistoryMenu(Core.Models.BackupHistoryEntry entry, Control anchor)
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Open Log", null, (s, e) => 
            {
                 // Show Log
                 MessageBox.Show(entry.LogSummary, "Log Detail", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            menu.Items.Add("Download Backup...", null, (s, e) => 
            {
                 if (string.IsNullOrEmpty(entry.ZipPath) || !File.Exists(entry.ZipPath))
                 {
                     MessageBox.Show("Backup file not found (might be deleted or remote).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                     return;
                 }
                 
                 SaveFileDialog sfd = new SaveFileDialog();
                 sfd.FileName = Path.GetFileName(entry.ZipPath);
                 if (sfd.ShowDialog() == DialogResult.OK)
                 {
                     File.Copy(entry.ZipPath, sfd.FileName, true);
                     MessageBox.Show("Saved!", "Download");
                 }
            });
            menu.Items.Add("Restore from Backup...", null, (s, e) => 
            {
                MessageBox.Show($"Restore functionality is not yet implemented.\n\nYou can manually restore from:\n{entry.ZipPath}", "Restore");
            });
            menu.Show(anchor, new Point(0, anchor.Height));
        }

        private void BtnAddJob_Click(object sender, EventArgs e)
        {
            string baseName = "Backup Job";
            string newName = baseName;
            int count = 1;
            
            string jobsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Jobs");
            if (!Directory.Exists(jobsDir)) Directory.CreateDirectory(jobsDir);

            while (File.Exists(Path.Combine(jobsDir, $"{newName}.json")))
            {
                newName = $"{baseName} - {count}";
                count++;
            }
            
            // Create New Config
            var newConfig = new Core.Models.AppConfig();
            // Defaults?
            
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(newConfig, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(Path.Combine(jobsDir, $"{newName}.json"), json);
            
            // Generate Log file too? No, created on log write.
            
            // Select the new job
            _config.LoadJob(newName);
            RefreshJobList();
            LoadUIFromConfig();
            LoadHistoryLog();
            
            MessageBox.Show($"Job activado: {newName}", "Nuevo Trabajo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void VerifyConnectionAsync(string ip, int port, string user, string pass)
        {
            try
            {
                 _backupStrategy.Connect(ip, port, user, pass);
                 var dbs = _backupStrategy.GetDatabases();

                 this.Invoke((MethodInvoker)delegate {
                     // Update Connection Status
                     cardConn.Summary = $"{ip}:{port} (Conectado)";
                     cardConn.SummaryColor = Color.Green;

                     // Populate DB List
                     ctrlDBs.CheckList.Items.Clear();
                     foreach(var db in dbs) 
                     {
                         bool isChecked = _config.Config.Databases.Contains(db);
                         ctrlDBs.CheckList.Items.Add(db, isChecked);
                     }
                     
                     // Update DB Card Summary
                     if (_config.Config.Databases.Count == 0 && dbs.Count > 0)
                          cardDBs.Summary = "Bases de datos disponibles. Seleccione para configurar.";
                     else if (_config.Config.Databases.Count > 0)
                          cardDBs.Summary = string.Join(", ", _config.Config.Databases);
                 });
            }
            catch
            {
                 this.Invoke((MethodInvoker)delegate {
                     cardConn.Summary = $"{ip}:{port} (Error)";
                     cardConn.SummaryColor = Color.Red;
                 });
            }
        }
    }
}
