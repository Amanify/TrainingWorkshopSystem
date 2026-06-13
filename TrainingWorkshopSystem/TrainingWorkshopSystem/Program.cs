using System;
using System.Windows.Forms;
using TrainingWorkshopSystem.Data;
using TrainingWorkshopSystem.Forms;

namespace TrainingWorkshopSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Ensure the LocalDB database and tables exist before the UI starts.
                DatabaseInitializer.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The application could not initialise the local database.\n\n" +
                    "Please make sure SQL Server Express LocalDB is installed.\n\n" +
                    "Error details: " + ex.Message,
                    "Database initialisation failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
