using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms.Controls
{
    public class DestinationControl : UserControl
    {
        public TextBox TxtPath;
        public Button BtnBrowse;
        public Button BtnCompression;

        // Retention
        public CheckBox ChkRetention;
        public RadioButton RbDays;
        public RadioButton RbCount;
        public NumericUpDown NumRetention;

        public DestinationControl()
        {
            this.Size = new Size(500, 350);
            this.BackColor = Color.White;

            int y = 20;

            // Header
            Label lblTitle = new Label { 
                Text = "Destino y Almacenamiento", 
                Font = new Font("Segoe UI", 12, FontStyle.Bold), 
                ForeColor = Color.FromArgb(0, 51, 153),
                Location = new Point(10, y), 
                AutoSize = true 
            };
            this.Controls.Add(lblTitle);
            y += 40;

            // 1. Path Group
            GroupBox grpPath = new GroupBox { Text = "Ubicación del Backup", Location = new Point(10, y), Size = new Size(480, 80) };
            
            Label lblType = new Label { Text = "Carpeta Local, Red o USB:", Location = new Point(15, 25), AutoSize = true };
            grpPath.Controls.Add(lblType);

            TxtPath = new TextBox { Location = new Point(15, 45), Size = new Size(360, 23) };
            grpPath.Controls.Add(TxtPath);

            BtnBrowse = new Button { Text = "...", Location = new Point(385, 44), Size = new Size(40, 25) };
            BtnBrowse.Click += (s, e) => {
                 using(var fbd = new FolderBrowserDialog()) {
                     if(fbd.ShowDialog() == DialogResult.OK) TxtPath.Text = fbd.SelectedPath;
                 }
            };
            grpPath.Controls.Add(BtnBrowse);
            
            this.Controls.Add(grpPath);
            y += 90;

            // 2. Retention Group
            GroupBox grpRet = new GroupBox { Text = "Política de Retención (Limpieza Automática)", Location = new Point(10, y), Size = new Size(480, 100) };
            
            ChkRetention = new CheckBox { Text = "Activar Limpieza Automática", Location = new Point(15, 25), AutoSize = true, Checked = true };
            grpRet.Controls.Add(ChkRetention);

            Label lblKeep = new Label { Text = "Mantener:", Location = new Point(40, 55), AutoSize = true };
            grpRet.Controls.Add(lblKeep);

            NumRetention = new NumericUpDown { Location = new Point(110, 53), Size = new Size(60, 23), Minimum = 1, Maximum = 999, Value = 30 };
            grpRet.Controls.Add(NumRetention);

            Panel pnlModes = new Panel { Location = new Point(180, 50), Size = new Size(250, 30) };
            RbDays = new RadioButton { Text = "Días de antigüedad", Location = new Point(0, 3), AutoSize = true, Checked = true };
            RbCount = new RadioButton { Text = "Archivos recientes (Cantidad)", Location = new Point(130, 3), AutoSize = true };
            
            pnlModes.Controls.Add(RbDays);
            pnlModes.Controls.Add(RbCount);
            grpRet.Controls.Add(pnlModes);

            // Wiring
            ChkRetention.CheckedChanged += (s, e) => {
                NumRetention.Enabled = ChkRetention.Checked;
                pnlModes.Enabled = ChkRetention.Checked;
            };

            this.Controls.Add(grpRet);
            y += 110;

            // 3. Extra
            BtnCompression = new Button { 
                Text = "Opciones Avanzadas (Compresión/Cifrado) ⚙", 
                Location = new Point(10, y), 
                Size = new Size(280, 30), 
                FlatStyle = FlatStyle.System 
            };
            this.Controls.Add(BtnCompression);
        }
    }
}
