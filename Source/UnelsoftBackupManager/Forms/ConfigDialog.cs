using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms
{
    public class ConfigDialog : Form
    {
        public Button BtnSave;
        public Button BtnCancel;
        private Panel contentPanel;

        public ConfigDialog(string title, Control userControl)
        {
            this.Text = title;
            this.Size = new Size(700, 700); // Increased height for EmailControl
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            
            // Buttons Panel
            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 50;
            bottomPanel.BackColor = Color.WhiteSmoke;
            this.Controls.Add(bottomPanel);

            BtnSave = new Button();
            BtnSave.Text = "Guardar y Cerrar";
            BtnSave.DialogResult = DialogResult.OK;
            BtnSave.Location = new Point(300, 10);
            BtnSave.Size = new Size(130, 30);
            BtnSave.BackColor = Color.SteelBlue;
            BtnSave.ForeColor = Color.White;
            BtnSave.FlatStyle = FlatStyle.Flat;
            bottomPanel.Controls.Add(BtnSave);

            BtnCancel = new Button();
            BtnCancel.Text = "Cancelar";
            BtnCancel.DialogResult = DialogResult.Cancel;
            BtnCancel.Location = new Point(450, 10);
            BtnCancel.Size = new Size(80, 30);
            bottomPanel.Controls.Add(BtnCancel);

            // Content Panel
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(20);
            contentPanel.BackColor = Color.White;
            this.Controls.Add(contentPanel);

            // Add the passed UserControl
            userControl.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(userControl);
            
            this.AcceptButton = BtnSave;
            this.CancelButton = BtnCancel;
        }
    }
}
