using System;
using System.Windows.Forms;
using TrainingWorkshopSystem.Data;
using TrainingWorkshopSystem.Models;

namespace TrainingWorkshopSystem.Forms
{
    public partial class WorkshopForm : Form
    {
        private readonly WorkshopRepository _repo = new();
        private Workshop _current;

        public WorkshopForm()
        {
            InitializeComponent();
            Load += (_, _) => Reload();
            grid.SelectionChanged += Grid_SelectionChanged;
            btnNew.Click    += (_, _) => ClearForm();
            btnSave.Click   += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click  += (_, _) => Close();
        }

        private void Reload()
        {
            try
            {
                grid.AutoGenerateColumns = false;
                grid.DataSource = _repo.GetAll();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Workshops",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is Workshop w)
            {
                _current = w;
                txtTitle.Text       = w.Title;
                txtCategory.Text    = w.Category;
                txtDescription.Text = w.Description;
                lblMode.Text = $"Editing workshop #{w.Id}";
                btnDelete.Enabled = true;
            }
        }

        private void ClearForm()
        {
            _current = null;
            txtTitle.Clear();
            txtCategory.Clear();
            txtDescription.Clear();
            lblMode.Text = "New workshop";
            btnDelete.Enabled = false;
            grid.ClearSelection();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var w = _current ?? new Workshop();
                w.Title       = txtTitle.Text.Trim();
                w.Category    = txtCategory.Text.Trim();
                w.Description = txtDescription.Text.Trim();

                if (_current == null) _repo.Add(w);
                else                  _repo.Update(w);

                Reload();
            }
            catch (ArgumentException ax)
            {
                MessageBox.Show(ax.Message, "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_current == null) return;
            var ok = MessageBox.Show(
                $"Delete '{_current.Title}'? All its sessions and enrolments will be removed.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;
            try { _repo.Delete(_current.Id); Reload(); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
