using System;
using System.Drawing;
using System.Windows.Forms;

namespace UnelsoftBackupManager.Forms.Controls
{
    public class AdvancedSqlControl : UserControl
    {
        public CheckBox ChkTransaction, ChkLockTables, ChkStructure, ChkData, ChkDropTable, ChkProcedures;
        public ComboBox CmbExportType;
        public TextBox TxtExtraArgs;

        public AdvancedSqlControl()
        {
            this.Size = new Size(600, 450);
            this.BackColor = Color.White;
            
            int col1 = 20;
            int col2 = 320;
            int y = 10;

            Label lblTitle = new Label { Text = "Output SQL file options", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(50, y), AutoSize = true };
            this.Controls.Add(lblTitle);
            y += 30;

            Label lblDesc = new Label { Text = "Here you can set the options for the generated SQL backup file.", Location = new Point(20, y), AutoSize = true, ForeColor = Color.Gray };
            this.Controls.Add(lblDesc);
            y += 30;

            // Top Checkboxes
            ChkTransaction = AddCheck("Enclose export in a transaction --single-transaction", col1, ref y);
            ChkLockTables = AddCheck("Lock all tables --lock-tables", col1, ref y);
            y += 10; // Spacing

            // Structure Section
            CheckBox chkStructHeader = new CheckBox { Text = "Structure", Location = new Point(col1, y), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            this.Controls.Add(chkStructHeader);
            y += 25;

            ChkDropTable = AddCheck("Add DROP TABLE statement", col1 + 20, ref y);
            AddCheck("Enclose object names --quote-names", col1 + 20, ref y, true);
            ChkProcedures = AddCheck("Add CREATE PROCEDURE / FUNCTION", col1 + 20, ref y, true);
            AddCheck("Add IF NOT EXIST", col1 + 20, ref y, true);
            AddCheck("Add CREATE DATABASE statement", col1 + 20, ref y, true);

            // Data Section (Right Col)
            int ry = 80; // Reset Y for right col
             
            // Stats column
            Label lblStats = new Label { Text = "Generate statistics histograms", Location = new Point(col2, ry) };
            // Skipped complex combos for brevity, focusing on main visuals

            ry += 50;
            CheckBox chkDataHeader = new CheckBox { Text = "Data", Location = new Point(col2, ry), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            this.Controls.Add(chkDataHeader);
            ry += 25;
            
            AddCheck("Complete inserts", col2 + 20, ref ry, true);
            AddCheck("Extended inserts", col2 + 20, ref ry, true);
            
            Label lblMax = new Label { Text = "Max allowed packet (MB)", Location = new Point(col2 + 20, ry+3), AutoSize = true };
            this.Controls.Add(lblMax);
            NumericUpDown numMax = new NumericUpDown { Location = new Point(col2 + 180, ry), Size = new Size(60, 23), Maximum = 10000, Value = 1024 };
            this.Controls.Add(numMax);
            ry += 35;

            Label lblExp = new Label { Text = "Export type", Location = new Point(col2 + 20, ry+3), AutoSize = true };
            this.Controls.Add(lblExp);
            CmbExportType = new ComboBox { Location = new Point(col2 + 100, ry), Size = new Size(100, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            CmbExportType.Items.Add("Insert");
            CmbExportType.SelectedIndex = 0;
            this.Controls.Add(CmbExportType);

            // Bottom Extra Args
            int bottomY = Math.Max(y, ry) + 20;
            Label lblExtra = new Label { Text = "Extra command line parameters", Location = new Point(col1, bottomY), AutoSize = true };
            this.Controls.Add(lblExtra);
            
            TxtExtraArgs = new TextBox { Location = new Point(col1, bottomY + 20), Width = 560 };
            this.Controls.Add(TxtExtraArgs);
        }

        private CheckBox AddCheck(string text, int x, ref int y, bool check = false)
        {
            CheckBox cb = new CheckBox { Text = text, Location = new Point(x, y), AutoSize = true, Checked = check };
            this.Controls.Add(cb);
            y += 25;
            return cb;
        }
    }
}
