using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms
{
    public class InputPasswordDialog : Form
    {
        private TextBox txtPassword;
        private Button btnOk;
        private Button btnCancel;
        private Label lblInstruction;

        public string Password => txtPassword.Text;

        public InputPasswordDialog()
        {
            this.Text = "Autorización Requerida";
            this.Size = new Size(350, 180);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblInstruction = new Label();
            lblInstruction.Text = "Ingresa tu contraseña de Windows para programar la tarea:";
            lblInstruction.Location = new Point(15, 20);
            lblInstruction.AutoSize = true;
            this.Controls.Add(lblInstruction);

            txtPassword = new TextBox();
            txtPassword.PasswordChar = '*';
            txtPassword.Location = new Point(15, 50);
            txtPassword.Size = new Size(300, 23);
            this.Controls.Add(txtPassword);

            btnOk = new Button();
            btnOk.Text = "Aceptar";
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(150, 90);
            this.Controls.Add(btnOk);

            btnCancel = new Button();
            btnCancel.Text = "Cancelar";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(240, 90);
            this.Controls.Add(btnCancel);
            
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }
}
