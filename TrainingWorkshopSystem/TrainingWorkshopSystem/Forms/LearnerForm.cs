using System;
using System.Windows.Forms;
using TrainingWorkshopSystem.Data;
using TrainingWorkshopSystem.Models;

namespace TrainingWorkshopSystem.Forms
{
    public partial class LearnerForm : Form
    {
        private readonly LearnerRepository _repo = new();
        private Learner _current;

        public LearnerForm()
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
                MessageBox.Show("Failed to load learners.\n\n" + ex.Message,
                    "Learners", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is Learner l)
            {
                _current = l;
                txtFirstName.Text = l.FirstName;
                txtLastName.Text  = l.LastName;
                txtEmail.Text     = l.Email;
                txtPhone.Text     = l.Phone;
                dtDob.Value       = l.DateOfBirth ?? DateTime.Today;
                chkHasDob.Checked = l.DateOfBirth.HasValue;
                lblMode.Text = $"Editing learner #{l.Id}";
                btnDelete.Enabled = true;
            }
        }

        private void ClearForm()
        {
            _current = null;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            dtDob.Value = DateTime.Today;
            chkHasDob.Checked = false;
            lblMode.Text = "New learner";
            btnDelete.Enabled = false;
            grid.ClearSelection();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var l = _current ?? new Learner();
                l.FirstName = txtFirstName.Text.Trim();
                l.LastName  = txtLastName.Text.Trim();
                l.Email     = txtEmail.Text.Trim();
                l.Phone     = txtPhone.Text.Trim();
                l.DateOfBirth = chkHasDob.Checked ? dtDob.Value.Date : (DateTime?)null;

                if (_current == null)
                {
                    var id = _repo.Add(l);
                    MessageBox.Show($"Learner created (Id={id}).", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _repo.Update(l);
                    MessageBox.Show("Learner updated.", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Reload();
            }
            catch (ArgumentException ax)
            {
                MessageBox.Show(ax.Message, "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Microsoft.Data.SqlClient.SqlException sx) when (sx.Number == 2627 || sx.Number == 2601)
            {
                MessageBox.Show("A learner with this email already exists.",
                    "Duplicate email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save learner.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_current == null) return;
            var ok = MessageBox.Show(
                $"Delete learner '{_current.FullName}'?\nAll their enrolments will also be removed.",
                "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            try
            {
                _repo.Delete(_current.Id);
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete learner.\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
