using System.Drawing;
using System.Windows.Forms;

namespace TrainingWorkshopSystem.Forms
{
    partial class LearnerForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView grid;
        private TextBox txtFirstName, txtLastName, txtEmail, txtPhone;
        private DateTimePicker dtDob;
        private CheckBox chkHasDob;
        private Button btnNew, btnSave, btnDelete, btnClose;
        private Label lblMode;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text = "Learners";
            ClientSize = new Size(980, 560);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);

            var lblTitle = new Label
            {
                Text = "Learners",
                Font = new Font("Segoe UI Semibold", 16F),
                AutoSize = true,
                Location = new Point(20, 16)
            };

            grid = new DataGridView
            {
                Location = new Point(20, 56),
                Size = new Size(560, 460),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id",        DataPropertyName = "Id",        Width = 50 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "First",     DataPropertyName = "FirstName" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Last",      DataPropertyName = "LastName" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email",     DataPropertyName = "Email" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Phone",     DataPropertyName = "Phone" });

            // Edit panel
            var pnl = new Panel
            {
                Location = new Point(600, 56),
                Size = new Size(360, 460),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblMode = new Label
            {
                Text = "New learner",
                Font = new Font("Segoe UI Semibold", 11F),
                AutoSize = true,
                Location = new Point(16, 12)
            };

            (txtFirstName, _) = AddField(pnl, "First name *", 50);
            (txtLastName,  _) = AddField(pnl, "Last name *",  100);
            (txtEmail,     _) = AddField(pnl, "Email *",      150);
            (txtPhone,     _) = AddField(pnl, "Phone",        200);

            var lblDob = new Label
            {
                Text = "Date of birth",
                AutoSize = true,
                Location = new Point(16, 254)
            };
            chkHasDob = new CheckBox
            {
                Text = "Has DOB",
                Location = new Point(16, 274),
                AutoSize = true
            };
            dtDob = new DateTimePicker
            {
                Location = new Point(120, 272),
                Size = new Size(210, 23),
                Format = DateTimePickerFormat.Short
            };

            btnNew = new Button
            {
                Text = "New",
                Location = new Point(16, 380),
                Size = new Size(90, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240)
            };
            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(116, 380),
                Size = new Size(110, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnDelete = new Button
            {
                Text = "Delete",
                Location = new Point(236, 380),
                Size = new Size(100, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Enabled = false
            };
            btnDelete.FlatAppearance.BorderSize = 0;

            pnl.Controls.AddRange(new Control[] { lblMode, lblDob, chkHasDob, dtDob, btnNew, btnSave, btnDelete });

            btnClose = new Button
            {
                Text = "Close",
                Location = new Point(870, 522),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            Controls.AddRange(new Control[] { lblTitle, grid, pnl, btnClose });
        }

        private static (TextBox tb, Label lbl) AddField(Panel host, string label, int y)
        {
            var l = new Label { Text = label, AutoSize = true, Location = new Point(16, y) };
            var t = new TextBox { Location = new Point(16, y + 20), Size = new Size(314, 23) };
            host.Controls.Add(l);
            host.Controls.Add(t);
            return (t, l);
        }
    }
}
