using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms.Controls
{
    public class ScheduleControl : UserControl
    {
        // --- Header ---
        public CheckBox ChkEnabled; // Master Switch
        public Label LblNextRun;
        public LinkLabel LnkOpenTaskScheduler; // New Link
        
        // --- BACKWARD COMPATIBILITY (Legacy) ---
        public Button BtnAdd = new Button();
        public Button BtnRemove = new Button();
        public ListBox LstTimes = new ListBox();
        public DateTimePicker DtpTime = new DateTimePicker();
        // ---------------------------------------
        
        // --- Modes ---
        public TabControl TabModes;
        public TabPage PageDaily;
        public TabPage PageWeekly;
        public TabPage PageInterval;

        // Mode: Daily
        public ListBox LstDailyTimes;
        public DateTimePicker DtpDailyTime;
        public Button BtnDailyAdd, BtnDailyRemove;

        // Mode: Weekly
        public CheckBox[] ChkDays; // 0=Sun, 6=Sat
        public DateTimePicker DtpWeeklyTime;

        // Mode: Interval
        public NumericUpDown NumIntVal;
        public ComboBox CmbIntUnit;
        public DateTimePicker DtpIntStart;

        // --- Resilience ---
        public CheckBox ChkRunAsService;
        public CheckBox ChkRetry;
        public NumericUpDown NumRetryCount;
        public NumericUpDown NumRetryMin;

        public ScheduleControl()
        {
            this.Size = new Size(600, 450);
            this.BackColor = Color.White;

            // 1. Header (Master Switch & Status)
            // Increased height to prevent overlap
            Panel pnlHead = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.FromArgb(245,245,245) };
            
            ChkEnabled = new CheckBox { 
                Text = "ACTIVAR RESPALDO AUTOMÁTICO", 
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 10), 
                AutoSize = true,
                ForeColor = Color.FromArgb(0, 120, 215)
            };
            pnlHead.Controls.Add(ChkEnabled);

            // Link moved slightly
            LnkOpenTaskScheduler = new LinkLabel {
                Text = "Abrir Programador de Tareas (Windows)",
                Location = new Point(350, 12),
                AutoSize = true,
                LinkColor = Color.FromArgb(0, 120, 215)
            };
            pnlHead.Controls.Add(LnkOpenTaskScheduler); 

            // Label text adjusted and moved down
            LblNextRun = new Label {
                Text = "Próxima ejecución: Calculando...",
                Location = new Point(15, 40), // Moved down
                AutoSize = true,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 9)
            };
            pnlHead.Controls.Add(LblNextRun);
            
            this.Controls.Add(pnlHead);

            // 2. Resilience Footer (Dock Bottom)
            // Reduced height slightly to give more space for TabControl in small screens
            Panel pnlFoot = new Panel { Dock = DockStyle.Bottom, Height = 90, BackColor = Color.White };
            pnlFoot.Paint += (s,e) => ControlPaint.DrawBorder(e.Graphics, pnlFoot.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
            
            ChkRunAsService = new CheckBox { Text = "Ejecutar incluso si no he iniciado sesión (Service Mode)", Location = new Point(15, 5), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            pnlFoot.Controls.Add(ChkRunAsService);

            ChkRetry = new CheckBox { Text = "Si falla, reintentar automáticamente:", Location = new Point(15, 35), AutoSize = true };
            pnlFoot.Controls.Add(ChkRetry);

            NumRetryCount = new NumericUpDown { Value = 3, Minimum = 1, Width = 40, Location = new Point(230, 35) };
            pnlFoot.Controls.Add(NumRetryCount);
            pnlFoot.Controls.Add(new Label { Text = "veces, cada", Location = new Point(275, 37), AutoSize = true });
            
            NumRetryMin = new NumericUpDown { Value = 10, Minimum = 1, Width = 40, Location = new Point(345, 35) };
            pnlFoot.Controls.Add(NumRetryMin);
            pnlFoot.Controls.Add(new Label { Text = "minutos.", Location = new Point(390, 37), AutoSize = true });

            this.Controls.Add(pnlFoot);

            // 3. Tabs (Fill)
            TabModes = new TabControl { Dock = DockStyle.Fill };
            
            // -- Page: Diario --
            PageDaily = new TabPage("Diario (Horas Fijas)");
            PageDaily.BackColor = Color.White;
            SetupDaily(PageDaily);
            TabModes.TabPages.Add(PageDaily);

            // -- Page: Semanal --
            PageWeekly = new TabPage("Semanal (Días Específicos)");
            PageWeekly.BackColor = Color.White;
            SetupWeekly(PageWeekly);
            TabModes.TabPages.Add(PageWeekly);

            // -- Page: Intervalo --
            PageInterval = new TabPage("Intervalo (Cíclico)");
            PageInterval.BackColor = Color.White;
            SetupInterval(PageInterval);
            TabModes.TabPages.Add(PageInterval);

            this.Controls.Add(TabModes);
            pnlHead.SendToBack(); // Ensure dock order correct? No, Fill must be added last or use BringToFront
            TabModes.BringToFront();
        }

        private void SetupDaily(TabPage p)
        {
            p.Controls.Add(new Label { Text = "Añade las horas exactas para el backup:", Location = new Point(20, 20), AutoSize = true });
            
            DtpDailyTime = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true, Location = new Point(20, 50), Width = 100, Font = new Font("Segoe UI", 12) };
            p.Controls.Add(DtpDailyTime);

            BtnDailyAdd = new Button { Text = "Agregar", Location = new Point(130, 49), Size = new Size(80, 30), BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(BtnDailyAdd);

            BtnDailyRemove = new Button { Text = "Quitar", Location = new Point(220, 49), Size = new Size(80, 30), BackColor = Color.LightCoral, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(BtnDailyRemove);

            LstDailyTimes = new ListBox { Location = new Point(20, 90), Size = new Size(280, 120), Font = new Font("Segoe UI", 10) };
            p.Controls.Add(LstDailyTimes);

            // Wiring
             BtnDailyAdd.Click += (s, e) => {
                string t = DtpDailyTime.Value.ToString("HH:mm");
                if (!LstDailyTimes.Items.Contains(t)) {
                    LstDailyTimes.Items.Add(t);
                    var list = new System.Collections.ArrayList(LstDailyTimes.Items);
                    list.Sort();
                    LstDailyTimes.Items.Clear();
                    foreach(var item in list) LstDailyTimes.Items.Add(item);
                }
            };
            BtnDailyRemove.Click += (s, e) => { if (LstDailyTimes.SelectedItem != null) LstDailyTimes.Items.Remove(LstDailyTimes.SelectedItem); };
        }

        private void SetupWeekly(TabPage p)
        {
            p.Controls.Add(new Label { Text = "Selecciona los días de la semana:", Location = new Point(20, 20), AutoSize = true });
            
            string[] days = { "Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado" };
            ChkDays = new CheckBox[7];
            for(int i=0; i<7; i++)
            {
                ChkDays[i] = new CheckBox { Text = days[i], Location = new Point(30, 50 + (i*30)), AutoSize = true };
                p.Controls.Add(ChkDays[i]);
            }

            p.Controls.Add(new Label { Text = "Hora de ejecución:", Location = new Point(250, 50), AutoSize = true });
            DtpWeeklyTime = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true, Location = new Point(250, 75), Width = 100, Font = new Font("Segoe UI", 12) };
            p.Controls.Add(DtpWeeklyTime);
        }

        private void SetupInterval(TabPage p)
        {
            p.Controls.Add(new Label { Text = "Ejecutar backup cada:", Location = new Point(20, 30), AutoSize = true });
            
            NumIntVal = new NumericUpDown { Value = 4, Minimum = 1, Maximum = 100, Location = new Point(150, 28), Width = 60 };
            p.Controls.Add(NumIntVal);

            CmbIntUnit = new ComboBox { Location = new Point(220, 27), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            CmbIntUnit.Items.AddRange(new object[] { "Horas", "Minutos" });
            CmbIntUnit.SelectedIndex = 0;
            p.Controls.Add(CmbIntUnit);

            p.Controls.Add(new Label { Text = "Comenzando a las:", Location = new Point(20, 80), AutoSize = true });
            DtpIntStart = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true, Location = new Point(150, 78), Width = 100 };
            p.Controls.Add(DtpIntStart);
        }
    }
}
