using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms.Controls
{
    public class EmailControl : UserControl
    {
        public TextBox TxtEmails;
        public RadioButton RbGmail, RbCustom;
        public CheckBox ChkTimeoutNotify;
        public NumericUpDown NumTimeout;
        public CheckBox ChkSendSuccess;
        public CheckBox ChkSendFailure;
        public Button BtnSendTest;

        // Container for Server Config (Hidden in Gmail)
        public Panel PnlServerConfig; 
        
        // Settings Fields
        public TextBox TxtFromEmail;
        public TextBox TxtSmtpServer;
        public NumericUpDown NumSmtpPort;
        public CheckBox ChkSsl;

        // Container for Auth (Always Visible)
        public Panel PnlAuth;
        public TextBox TxtSmtpUser;
        public TextBox TxtSmtpPass;

        public EmailControl()
        {
            this.Size = new Size(500, 650);
            this.BackColor = Color.White;

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.TopDown;
            flow.WrapContents = false;
            flow.AutoScroll = true;
            this.Controls.Add(flow);
            
            // 1. Destinatarios (Priority #1)
            Panel pnlTo = new Panel { Size = new Size(480, 60), BackColor = Color.White };
            pnlTo.Controls.Add(new Label { Text = "Destinatarios (Correos separados por coma):", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(10, 5), AutoSize = true });
            
            TxtEmails = new TextBox { Location = new Point(10, 30), Width = 450, Font = new Font("Segoe UI", 10) };
            pnlTo.Controls.Add(TxtEmails);
            flow.Controls.Add(pnlTo);

            // 2. Tipo Servidor
            Panel pnlType = new Panel { Size = new Size(480, 50), BackColor = Color.White };
            pnlType.Controls.Add(new Label { Text = "Servidor de Correo:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(10, 5), AutoSize = true });
            
            RbGmail = new RadioButton { Text = "Gmail (Recomendado)", Location = new Point(20, 25), AutoSize = true };
            pnlType.Controls.Add(RbGmail);

            RbCustom = new RadioButton { Text = "Otro SMTP (Custom)", Location = new Point(180, 25), AutoSize = true, Checked = true };
            pnlType.Controls.Add(RbCustom);
            flow.Controls.Add(pnlType);

            // 3. Autenticación (Common)
            PnlAuth = new Panel { Size = new Size(480, 110), BackColor = Color.White };
            int ay = 5;
            PnlAuth.Controls.Add(new Label { Text = "Autenticación (Credenciales):", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(10, ay), AutoSize = true });
            ay += 25;

            PnlAuth.Controls.Add(new Label { Text = "Usuario / Correo:", Location = new Point(10, ay+3), AutoSize = true });
            TxtSmtpUser = new TextBox { Location = new Point(120, ay), Width = 300 };
            PnlAuth.Controls.Add(TxtSmtpUser);
            ay += 30;

            PnlAuth.Controls.Add(new Label { Text = "Contraseña:", Location = new Point(10, ay+3), AutoSize = true });
            TxtSmtpPass = new TextBox { Location = new Point(120, ay), Width = 300, PasswordChar = '•' };
            PnlAuth.Controls.Add(TxtSmtpPass);
            ay += 25;

            Label lblHint = new Label { Text = "Nota para Gmail: Debe usar una 'Contraseña de Aplicación'.", Location = new Point(120, ay), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 8) };
            PnlAuth.Controls.Add(lblHint);
            flow.Controls.Add(PnlAuth);

            // 4. Config Avanzada (Custom)
            PnlServerConfig = new Panel { Size = new Size(480, 110), BackColor = Color.WhiteSmoke }; // Distinct bg
            
            int py = 5;
            PnlServerConfig.Controls.Add(new Label { Text = "Configuración Avanzada SMTP:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(10, py), AutoSize = true });
            py += 25;

            PnlServerConfig.Controls.Add(new Label { Text = "Servidor SMTP:", Location = new Point(10, py+3), AutoSize = true });
            TxtSmtpServer = new TextBox { Location = new Point(120, py), Width = 200 };
            PnlServerConfig.Controls.Add(TxtSmtpServer);

            PnlServerConfig.Controls.Add(new Label { Text = "Puerto:", Location = new Point(330, py+3), AutoSize = true });
            NumSmtpPort = new NumericUpDown { Location = new Point(380, py), Width = 55, Maximum = 65535, Value = 587 };
            PnlServerConfig.Controls.Add(NumSmtpPort);
            py += 30;

            PnlServerConfig.Controls.Add(new Label { Text = "Email Remitente:", Location = new Point(10, py+3), AutoSize = true });
            TxtFromEmail = new TextBox { Location = new Point(120, py), Width = 300 };
            PnlServerConfig.Controls.Add(TxtFromEmail);
            py += 30;

            ChkSsl = new CheckBox { Text = "Usar SSL/TLS", Location = new Point(120, py), AutoSize = true, Checked = true };
            PnlServerConfig.Controls.Add(ChkSsl);
            flow.Controls.Add(PnlServerConfig);

            // 5. Opciones de Envío
            Panel pnlOpts = new Panel { Size = new Size(480, 100), BackColor = Color.White };
            int oy = 5;
            pnlOpts.Controls.Add(new Label { Text = "Reglas de Envío:", Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(10, oy), AutoSize = true });
            oy += 25;
            
            ChkSendSuccess = new CheckBox { Text = "Enviar Email si el backup es Exitoso", Location = new Point(20, oy), AutoSize = true, Checked = true };
            pnlOpts.Controls.Add(ChkSendSuccess);
            oy += 25;
            
            ChkSendFailure = new CheckBox { Text = "Enviar Email si ocurre un Error (Fallo)", Location = new Point(20, oy), AutoSize = true, Checked = true };
            pnlOpts.Controls.Add(ChkSendFailure);
            oy += 25;

            // Timeout
            Panel pnlTime = new Panel { Location = new Point(20, oy), Size = new Size(440, 25) };
            ChkTimeoutNotify = new CheckBox { Text = "Avisar si demora mas de", Location = new Point(0, 3), AutoSize = true };
            pnlTime.Controls.Add(ChkTimeoutNotify);
            NumTimeout = new NumericUpDown { Location = new Point(160, 0), Width = 50, Value = 60 };
            pnlTime.Controls.Add(NumTimeout);
            pnlTime.Controls.Add(new Label { Text = "minutos.", Location = new Point(215, 3), AutoSize = true });
            pnlOpts.Controls.Add(pnlTime);
            
            flow.Controls.Add(pnlOpts);

            // 6. Test Button
            Panel pnlTest = new Panel { Size = new Size(480, 50), BackColor = Color.White };
            BtnSendTest = new Button { 
                Text = "Enviar Correo de Prueba", 
                Location = new Point(150, 10), 
                Size = new Size(180, 30), 
                BackColor = Color.FromArgb(0, 120, 215), 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat 
            };
            pnlTest.Controls.Add(BtnSendTest);
            flow.Controls.Add(pnlTest);

            // Logic for Visibility
            RbGmail.CheckedChanged += (s, e) => { PnlServerConfig.Visible = !RbGmail.Checked; };
            RbCustom.CheckedChanged += (s, e) => { PnlServerConfig.Visible = RbCustom.Checked; };
        }
    }
}
