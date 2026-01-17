using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms.Controls
{
    public class CompressionControl : UserControl
    {
        public ComboBox CmbMethod;
        public ComboBox CmbLevel;
        public CheckBox ChkEncryptHeaders;
        public TextBox TxtPassword;
        public TextBox Txt7zPath;
        public Button BtnBrowse7z;
        public CheckBox ChkShowPass;

        public CompressionControl()
        {
            this.Size = new Size(480, 500);
            this.BackColor = Color.White;
            
            int y = 20;
            int w = 450;
            int labelW = 150;

            // --- Header ---
            Label lblTitle = new Label { 
                Text = "Compresión y Seguridad", 
                Font = new Font("Segoe UI", 12, FontStyle.Bold), 
                ForeColor = Color.FromArgb(0, 51, 153),
                Location = new Point(10, y), 
                AutoSize = true 
            };
            this.Controls.Add(lblTitle);
            y += 40;

            // --- Method ---
            GroupBox grpEngine = new GroupBox { Text = "Motor de Compresión", Location = new Point(10, y), Size = new Size(w, 80) };
            
            Label lblMethod = new Label { Text = "Formato:", Location = new Point(15, 25), AutoSize = true };
            CmbMethod = new ComboBox { Location = new Point(100, 22), Size = new Size(150, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            CmbMethod.Items.AddRange(new object[] { "Zip (Estándar)", "7-Zip (Avanzado)" });
            CmbMethod.SelectedIndex = 1; // Default 7-Zip
            
            Label lblLevel = new Label { Text = "Nivel:", Location = new Point(270, 25), AutoSize = true };
            CmbLevel = new ComboBox { Location = new Point(320, 22), Size = new Size(110, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            CmbLevel.Items.AddRange(new object[] { "Rápido", "Normal", "Ultra" });
            CmbLevel.SelectedIndex = 1;

            Label lblInfo = new Label { Text = "ℹ 7-Zip permite compresión máxima y encriptación robusta.", Location = new Point(15, 55), AutoSize = true, ForeColor = Color.Gray };

            grpEngine.Controls.Add(lblMethod);
            grpEngine.Controls.Add(CmbMethod);
            grpEngine.Controls.Add(lblLevel);
            grpEngine.Controls.Add(CmbLevel);
            grpEngine.Controls.Add(lblInfo);
            this.Controls.Add(grpEngine);
            y += 90;

            // --- Security ---
            GroupBox grpSec = new GroupBox { Text = "Seguridad (Cifrado AES-256)", Location = new Point(10, y), Size = new Size(w, 120) };
            
            Label lblPass = new Label { Text = "Contraseña:", Location = new Point(15, 30), AutoSize = true };
            TxtPassword = new TextBox { Location = new Point(100, 27), Size = new Size(200, 23), UseSystemPasswordChar = true };
            
            ChkShowPass = new CheckBox { Text = "👁", Location = new Point(310, 27), Size = new Size(30, 23), Appearance = Appearance.Button, TextAlign = ContentAlignment.MiddleCenter };
            ChkShowPass.Click += (s, e) => TxtPassword.UseSystemPasswordChar = !ChkShowPass.Checked;

            Label lblHintPass = new Label { Text = "(Dejar vacío para sin contraseña)", Location = new Point(100, 52), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 8) };

            ChkEncryptHeaders = new CheckBox { Text = "Cifrar nombres de archivo (Header Encryption)", Location = new Point(15, 80), AutoSize = true, Checked = true };
            
            grpSec.Controls.Add(lblPass);
            grpSec.Controls.Add(TxtPassword);
            grpSec.Controls.Add(ChkShowPass);
            grpSec.Controls.Add(lblHintPass);
            grpSec.Controls.Add(ChkEncryptHeaders);

            this.Controls.Add(grpSec);
            y += 130;

            // --- Advanced ---
            GroupBox grpAdv = new GroupBox { Text = "Ruta de Ejecutable (7z.exe)", Location = new Point(10, y), Size = new Size(w, 70) };
            
            Txt7zPath = new TextBox { Location = new Point(15, 25), Size = new Size(340, 23), Text = @"C:\Program Files\7-Zip\7z.exe" };
            BtnBrowse7z = new Button { Text = "...", Location = new Point(365, 24), Size = new Size(30, 25) };
            
            grpAdv.Controls.Add(Txt7zPath);
            grpAdv.Controls.Add(BtnBrowse7z);
            this.Controls.Add(grpAdv);
            y += 80;

            // Logic Wiring
            CmbMethod.SelectedIndexChanged += (s, e) => {
                bool is7z = CmbMethod.SelectedIndex == 1;
                ChkEncryptHeaders.Enabled = is7z;
                // Zip (standard) does not support AES-256 easily in .NET 4.5 baseline without extra libs, 
                // but DotNetZip does. If using native System.IO.Compression, zip encryption is weak.
                // We will rely on 7-Zip for security.
                if (!is7z) { 
                    ChkEncryptHeaders.Checked = false; 
                    lblInfo.Text = "⚠ Zip estándar tiene compresión y seguridad limitadas.";
                } else {
                    lblInfo.Text = "ℹ 7-Zip permite compresión máxima y encriptación robusta.";
                }
            };
        }
    }
}
