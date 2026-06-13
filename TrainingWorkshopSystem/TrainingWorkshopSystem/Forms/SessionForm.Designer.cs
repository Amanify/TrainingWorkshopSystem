using System.Drawing;
using System.Windows.Forms;

namespace TrainingWorkshopSystem.Forms
{
    partial class SessionForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView grid;
        private ComboBox cmbWorkshop;
        private DateTimePicker dtSession;
        private TextBox txtLocation, txtTrainer;
        private NumericUpDown numCapacity;
        private Button btnNew, btnSave, btnDelete, btnClose;
        private Label lblMode;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text = "Workshop Sessions";
            ClientSize = new Size(1060, 580);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);

            var lblTitle = new Label
            {
                Text = "Workshop Sessions",
                Font = new Font("Segoe UI Semibold", 16F),
                AutoSize = true,
                Location = new Point(20, 16)
            };

            grid = new DataGridView
            {
                Location = new Point(20, 56),
                Size = new Size(640, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id",       DataPropertyName = "Id",            Width = 50 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Workshop", DataPropertyName = "WorkshopTitle" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date",     DataPropertyName = "SessionDate" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Location", DataPropertyName = "Location" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cap",      DataPropertyName = "Capacity",     Width = 60 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Enrolled", DataPropertyName = "EnrolledCount" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Seats",    DataPropertyName = "SeatsAvailable" });

            var pnl = new Panel
            {
                Location = new Point(680, 56),
                Size = new Size(360, 480),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblMode = new Label
            {
                Text = "New session",
                Font = new Font("Segoe UI Semibold", 11F),
                AutoSize = true,
                Location = new Point(16, 12)
            };

            pnl.Controls.Add(new Label { Text = "Workshop *", AutoSize = true, Location = new Point(16, 50) });
            cmbWorkshop = new ComboBox
            {
                Location = new Point(16, 70),
                Size = new Size(314, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pnl.Controls.Add(cmbWorkshop);

            pnl.Controls.Add(new Label { Text = "Date & time *", AutoSize = true, Location = new Point(16, 110) });
            dtSession = new DateTimePicker
            {
                Location = new Point(16, 130),
                Size = new Size(314, 23),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd MMM yyyy   HH:mm"
            };
            pnl.Controls.Add(dtSession);

            pnl.Controls.Add(new Label { Text = "Location", AutoSize = true, Location = new Point(16, 170) });
            txtLocation = new TextBox { Location = new Point(16, 190), Size = new Size(314, 23) };
            pnl.Controls.Add(txtLocation);

            pnl.Controls.Add(new Label { Text = "Trainer", AutoSize = true, Location = new Point(16, 230) });
            txtTrainer = new TextBox { Location = new Point(16, 250), Size = new Size(314, 23) };
            pnl.Controls.Add(txtTrainer);

            pnl.Controls.Add(new Label { Text = "Capacity *", AutoSize = true, Location = new Point(16, 290) });
            numCapacity = new NumericUpDown
            {
                Location = new Point(16, 310),
                Size = new Size(120, 23),
                Minimum = 1,
                Maximum = 200,
                Value = 12
            };
            pnl.Controls.Add(numCapacity);

            btnNew = new Button
            {
                Text = "New",
                Location = new Point(16, 400),
                Size = new Size(90, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240)
            };
            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(116, 400),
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
                Location = new Point(236, 400),
                Size = new Size(100, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Enabled = false
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            pnl.Controls.AddRange(new Control[] { lblMode, btnNew, btnSave, btnDelete });

            btnClose = new Button
            {
                Text = "Close",
                Location = new Point(950, 542),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            Controls.AddRange(new Control[] { lblTitle, grid, pnl, btnClose });
        }
    }
}
