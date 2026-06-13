using System.Drawing;
using System.Windows.Forms;

namespace TrainingWorkshopSystem.Forms
{
    partial class EnrolmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbLearner, cmbSession;
        private Label lblSessionInfo;
        private DataGridView grid;
        private Button btnEnrol, btnCancel, btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text = "Enrolments";
            ClientSize = new Size(1060, 600);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);

            var lblTitle = new Label
            {
                Text = "Enrolments",
                Font = new Font("Segoe UI Semibold", 16F),
                AutoSize = true,
                Location = new Point(20, 16)
            };

            var pnlTop = new Panel
            {
                Location = new Point(20, 56),
                Size = new Size(1020, 130),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlTop.Controls.Add(new Label
            {
                Text = "Learner",
                AutoSize = true,
                Location = new Point(16, 14)
            });
            cmbLearner = new ComboBox
            {
                Location = new Point(16, 34),
                Size = new Size(360, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pnlTop.Controls.Add(cmbLearner);

            pnlTop.Controls.Add(new Label
            {
                Text = "Session",
                AutoSize = true,
                Location = new Point(400, 14)
            });
            cmbSession = new ComboBox
            {
                Location = new Point(400, 34),
                Size = new Size(460, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pnlTop.Controls.Add(cmbSession);

            lblSessionInfo = new Label
            {
                Text = "",
                AutoSize = true,
                Location = new Point(400, 62),
                Font = new Font("Segoe UI Semibold", 9F)
            };
            pnlTop.Controls.Add(lblSessionInfo);

            btnEnrol = new Button
            {
                Text = "Enrol Learner",
                Location = new Point(880, 30),
                Size = new Size(120, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F)
            };
            btnEnrol.FlatAppearance.BorderSize = 0;
            pnlTop.Controls.Add(btnEnrol);

            grid = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(1020, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id",          DataPropertyName = "Id",            Width = 50 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Learner",     DataPropertyName = "LearnerName" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email",       DataPropertyName = "LearnerEmail" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Workshop",    DataPropertyName = "WorkshopTitle" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Session date",DataPropertyName = "SessionDate" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status",      DataPropertyName = "Status" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Enrolled at", DataPropertyName = "EnrolledAt" });

            btnCancel = new Button
            {
                Text = "Cancel Selected Enrolment",
                Location = new Point(20, 552),
                Size = new Size(220, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            btnClose = new Button
            {
                Text = "Close",
                Location = new Point(950, 558),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            Controls.AddRange(new Control[] { lblTitle, pnlTop, grid, btnCancel, btnClose });
        }
    }
}
