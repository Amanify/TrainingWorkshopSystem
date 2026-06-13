using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TrainingWorkshopSystem.Data;
using TrainingWorkshopSystem.Models;

namespace TrainingWorkshopSystem.Forms
{
    public partial class EnrolmentForm : Form
    {
        private readonly EnrolmentRepository _enrolRepo = new();
        private readonly LearnerRepository  _learnerRepo = new();
        private readonly SessionRepository  _sessionRepo = new();

        public EnrolmentForm()
        {
            InitializeComponent();
            Load += (_, _) => LoadAll();
            cmbSession.SelectedIndexChanged += (_, _) => ShowSelectedSessionInfo();
            btnEnrol.Click  += BtnEnrol_Click;
            btnCancel.Click += BtnCancel_Click;
            btnClose.Click  += (_, _) => Close();
        }

        private void LoadAll()
        {
            try
            {
                var learners = _learnerRepo.GetAll();
                cmbLearner.DisplayMember = nameof(Learner.FullName);
                cmbLearner.ValueMember   = nameof(Learner.Id);
                cmbLearner.DataSource    = learners;

                var sessions = _sessionRepo.GetAll();
                cmbSession.DisplayMember = nameof(WorkshopSession.WorkshopTitle); // overridden below by ToString in dropdown
                cmbSession.ValueMember   = nameof(WorkshopSession.Id);
                cmbSession.DataSource    = sessions;
                // Use ToString() representation by enabling drawmode? Simpler: format manually.
                cmbSession.Format += (s, e) =>
                {
                    if (e.ListItem is WorkshopSession ws)
                        e.Value = $"{ws.WorkshopTitle} — {ws.SessionDate:dd MMM yyyy HH:mm} " +
                                  $"({ws.EnrolledCount}/{ws.Capacity})";
                };

                ReloadEnrolmentGrid();
                ShowSelectedSessionInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Enrolments",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReloadEnrolmentGrid()
        {
            grid.AutoGenerateColumns = false;
            grid.DataSource = _enrolRepo.GetAll();
        }

        private void ShowSelectedSessionInfo()
        {
            if (cmbSession.SelectedItem is WorkshopSession s)
            {
                lblSessionInfo.Text =
                    $"Capacity: {s.Capacity}   Enrolled: {s.EnrolledCount}   " +
                    $"Seats available: {s.SeatsAvailable}";
                lblSessionInfo.ForeColor = s.IsFull
                    ? System.Drawing.Color.FromArgb(220, 38, 38)
                    : System.Drawing.Color.FromArgb(15, 118, 110);
            }
            else
            {
                lblSessionInfo.Text = string.Empty;
            }
        }

        private void BtnEnrol_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLearner.SelectedItem is not Learner l ||
                    cmbSession.SelectedItem is not WorkshopSession s)
                {
                    MessageBox.Show("Please choose both a learner and a session.",
                        "Enrolment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var enrol = new Enrolment
                {
                    LearnerId = l.Id,
                    SessionId = s.Id
                };
                var id = _enrolRepo.Add(enrol);

                MessageBox.Show(
                    $"'{l.FullName}' has been enrolled in '{s.WorkshopTitle}' " +
                    $"on {s.SessionDate:dd MMM yyyy HH:mm}.",
                    "Enrolled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadAll();
            }
            catch (InvalidOperationException ix)
            {
                // Session full or duplicate
                MessageBox.Show(ix.Message, "Cannot enrol",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow?.DataBoundItem is not Enrolment en) return;

            var ok = MessageBox.Show(
                $"Cancel enrolment of '{en.LearnerName}' from '{en.WorkshopTitle}'?",
                "Confirm cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            try
            {
                _enrolRepo.Delete(en.Id);
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
