using System.Drawing;
using System.Windows.Forms;

namespace TrainingWorkshopSystem.Forms
{
    partial class WorkshopForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView grid;
        private TextBox txtTitle, txtCategory, txtDescription;
        private Button btnNew, btnSave, btnDelete, btnClose;
        private Label lblMode;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text = "Workshops";
            ClientSize = new Size(980, 560);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);

            var lblTitle = new Label
            {
                Text = "Workshops",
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
                RowHeadersVisible = false
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id",       DataPropertyName = "Id",       Width = 50 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Title",    DataPropertyName = "Title" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "Category" });

            var pnl = new Panel
            {
                Location = new Point(600, 56),
                Size = new Size(360, 460),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            lblMode = new Label
            {
                Text = "New workshop",
                Font = new Font("Segoe UI Semibold", 11F),
                AutoSize = true,
                Location = new Point(16, 12)
            };

            pnl.Controls.Add(new Label { Text = "Title *",    AutoSize = true, Location = new Point(16, 50) });
            txtTitle = new TextBox { Location = new Point(16, 70), Size = new Size(314, 23) };
            pnl.Controls.Add(txtTitle);

            pnl.Controls.Add(new Label { Text = "Category", AutoSize = true, Location = new Point(16, 110) });
            txtCategory = new TextBox { Location = new Point(16, 130), Size = new Size(314, 23) };
            pnl.Controls.Add(txtCategory);

            pnl.Controls.Add(new Label { Text = "Description", AutoSize = true, Location = new Point(16, 170) });
            txtDescription = new TextBox
            {
                Location = new Point(16, 190),
                Size = new Size(314, 130),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            pnl.Controls.Add(txtDescription);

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
            pnl.Controls.AddRange(new Control[] { lblMode, btnNew, btnSave, btnDelete });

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
    }
}
