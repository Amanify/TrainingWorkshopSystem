using System;
using System.Windows.Forms;
using TrainingWorkshopSystem.Data;
using TrainingWorkshopSystem.Models;

namespace TrainingWorkshopSystem.Forms
{
    public partial class SessionForm : Form
    {
        private readonly SessionRepository _repo = new();
        private readonly WorkshopRepository _workshopRepo = new();
        private WorkshopSession _current;

        public SessionForm()
        {
            InitializeComponent();
            Load += (_, _) =>
            {
                LoadWorkshops();
                Reload();
            };
            grid.SelectionChanged += Grid_SelectionChanged;
            btnNew.Click    += (_, _) => ClearForm();
            btnSave.Click   += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClose.Click  += (_, _) => Close();
        }

        private void LoadWorkshops()
        {
            try
            {
                cmbWorkshop.DisplayMember = "Title";
                cmbWorkshop.ValueMember   = "Id";
                cmbWorkshop.DataSource    = _workshopRepo.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Workshops",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                MessageBox.Show(ex.Message, "Sessions",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is WorkshopSession s)
            {
                _current = s;
                cmbWorkshop.SelectedValue = s.WorkshopId;
                dtSession.Value = s.SessionDate;
                txtLocation.Text = s.Location;
                txtTrainer.Text = s.Trainer;
                numCapacity.Value = s.Capacity;
                lblMode.Text = $"Editing session #{s.Id} — {s.EnrolledCount}/{s.Capacity} enrolled";
                btnDelete.Enabled = true;
            }
        }

        private void ClearForm()
        {
            _current = null;
            if (cmbWorkshop.Items.Count > 0) cmbWorkshop.SelectedIndex = 0;
            dtSession.Value = DateTime.Today.AddDays(7).AddHours(10);
            txtLocation.Clear();
            txtTrainer.Clear();
            numCapacity.Value = 12;
            lblMode.Text = "New session";
            btnDelete.Enabled = false;
            grid.ClearSelection();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var s = _current ?? new WorkshopSession();
                s.WorkshopId  = (int)(cmbWorkshop.SelectedValue ?? 0);
                s.SessionDate = dtSession.Value;
                s.Location    = txtLocation.Text.Trim();
                s.Trainer     = txtTrainer.Text.Trim();
                s.Capacity    = (int)numCapacity.Value;

                if (_current == null) _repo.Add(s);
                else                  _repo.Update(s);

                Reload();
            }
            catch (ArgumentException ax)
            {
                MessageBox.Show(ax.Message, "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ix)
            {
                MessageBox.Show(ix.Message, "Cannot save",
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
                $"Delete this session?\nAll enrolments for it will also be removed.",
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
