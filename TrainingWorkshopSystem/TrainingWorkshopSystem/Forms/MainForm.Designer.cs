using System.Drawing;
using System.Windows.Forms;

namespace TrainingWorkshopSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlLearners, pnlSessions, pnlEnrolments;
        private Label lblLearnerCount, lblSessionCount, lblEnrolmentCount;
        private Label lblLearnerCaption, lblSessionCaption, lblEnrolmentCaption;
        private Button btnLearners, btnWorkshops, btnSessions, btnEnrolments, btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text = "Training Workshop Registration System";
            ClientSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(820, 540);

            lblTitle = new Label
            {
                Text = "Training Workshop Registration",
                Font = new Font("Segoe UI Semibold", 20F),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Location = new Point(28, 22)
            };
            lblSubtitle = new Label
            {
                Text = "Dashboard — manage learners, sessions and enrolments",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(30, 64)
            };

            pnlLearners    = MakeCard(28,  110, Color.FromArgb(37, 99, 235));
            pnlSessions    = MakeCard(308, 110, Color.FromArgb(16, 185, 129));
            pnlEnrolments  = MakeCard(588, 110, Color.FromArgb(234, 88, 12));

            lblLearnerCaption   = MakeCardCaption(pnlLearners,   "Learners");
            lblSessionCaption   = MakeCardCaption(pnlSessions,   "Workshop Sessions");
            lblEnrolmentCaption = MakeCardCaption(pnlEnrolments, "Enrolments");

            lblLearnerCount   = MakeCardNumber(pnlLearners);
            lblSessionCount   = MakeCardNumber(pnlSessions);
            lblEnrolmentCount = MakeCardNumber(pnlEnrolments);

            btnLearners   = MakeNavButton("Manage Learners",   28,  300);
            btnWorkshops  = MakeNavButton("Manage Workshops",  238, 300);
            btnSessions   = MakeNavButton("Manage Sessions",   448, 300);
            btnEnrolments = MakeNavButton("Manage Enrolments", 658, 300);

            btnLearners.Click   += btnLearners_Click;
            btnWorkshops.Click  += btnWorkshops_Click;
            btnSessions.Click   += btnSessions_Click;
            btnEnrolments.Click += btnEnrolments_Click;

            btnExit = new Button
            {
                Text = "Exit",
                Size = new Size(120, 36),
                Location = new Point(750, 500),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F)
            };
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExit.Click += btnExit_Click;

            var lblHint = new Label
            {
                Text = "Tip: Capacity on each session is enforced automatically — " +
                       "a full session will reject new enrolments.",
                Font = new Font("Segoe UI Italic", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(30, 380)
            };

            Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle,
                pnlLearners, pnlSessions, pnlEnrolments,
                btnLearners, btnWorkshops, btnSessions, btnEnrolments,
                btnExit, lblHint
            });
        }

        private static Panel MakeCard(int x, int y, Color accent)
        {
            var p = new Panel
            {
                Size = new Size(260, 150),
                Location = new Point(x, y),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            // Top accent strip
            p.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = accent
            });
            return p;
        }

        private static Label MakeCardCaption(Panel host, string text)
        {
            var l = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Location = new Point(18, 24)
            };
            host.Controls.Add(l);
            return l;
        }

        private static Label MakeCardNumber(Panel host)
        {
            var l = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI Semibold", 36F),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Location = new Point(18, 60)
            };
            host.Controls.Add(l);
            return l;
        }

        private static Button MakeNavButton(string text, int x, int y)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(200, 50),
                Location = new Point(x, y),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
