using System;
using System.Windows.Forms;
using TrainingWorkshopSystem.Data;

namespace TrainingWorkshopSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly LearnerRepository _learners = new();
        private readonly SessionRepository _sessions = new();
        private readonly EnrolmentRepository _enrolments = new();

        public MainForm()
        {
            InitializeComponent();
            Load += (_, _) => RefreshCounts();
        }

        public void RefreshCounts()
        {
            try
            {
                lblLearnerCount.Text = _learners.Count().ToString();
                lblSessionCount.Text = _sessions.Count().ToString();
                lblEnrolmentCount.Text = _enrolments.Count().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard counts.\n\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OpenChild(Form child)
        {
            child.StartPosition = FormStartPosition.CenterParent;
            child.ShowDialog(this);
            RefreshCounts();
        }

        private void btnLearners_Click(object sender, EventArgs e)
            => OpenChild(new LearnerForm());

        private void btnWorkshops_Click(object sender, EventArgs e)
            => OpenChild(new WorkshopForm());

        private void btnSessions_Click(object sender, EventArgs e)
            => OpenChild(new SessionForm());

        private void btnEnrolments_Click(object sender, EventArgs e)
            => OpenChild(new EnrolmentForm());

        private void btnExit_Click(object sender, EventArgs e) => Close();
    }
}
