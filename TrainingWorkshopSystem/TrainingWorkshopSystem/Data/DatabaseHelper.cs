using System;
using System.Configuration;
using System.IO;
using Microsoft.Data.SqlClient;

namespace TrainingWorkshopSystem.Data
{
    /// <summary>
    /// Reads connection strings from App.config and provides a single
    /// place to open SqlConnections for the app.
    /// </summary>
    public static class DatabaseHelper
    {
        public static string MainConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["TrainingWorkshopDB"];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                    throw new InvalidOperationException(
                        "Connection string 'TrainingWorkshopDB' is missing from App.config.");
                return cs.ConnectionString;
            }
        }

        public static string MasterConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["MasterDB"];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                    throw new InvalidOperationException(
                        "Connection string 'MasterDB' is missing from App.config.");
                return cs.ConnectionString;
            }
        }

        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(MainConnectionString);
            conn.Open();
            return conn;
        }
    }

    /// <summary>
    /// Creates the database and tables on first run.
    /// Reads CreateDatabase.sql from the output folder.
    /// </summary>
    public static class DatabaseInitializer
    {
        public static void EnsureCreated()
        {
            // 1) Connect to master and create the DB if missing.
            using (var conn = new SqlConnection(DatabaseHelper.MasterConnectionString))
            {
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText =
                    "IF DB_ID('TrainingWorkshopDB') IS NULL CREATE DATABASE TrainingWorkshopDB;";
                cmd.ExecuteNonQuery();
            }

            // 2) Run the schema script against the new database.
            var sqlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                       "Database", "CreateDatabase.sql");

            if (!File.Exists(sqlPath))
                throw new FileNotFoundException(
                    "CreateDatabase.sql was not found in the output folder. " +
                    "Make sure its 'Copy to Output Directory' property is set to 'Copy if newer'.",
                    sqlPath);

            var script = File.ReadAllText(sqlPath);

            using (var conn = new SqlConnection(DatabaseHelper.MainConnectionString))
            {
                conn.Open();
                // Split on GO batches since CREATE TABLE etc. should run separately.
                foreach (var batch in script.Split(
                             new[] { "\nGO", "\r\nGO" },
                             StringSplitOptions.RemoveEmptyEntries))
                {
                    var trimmed = batch.Trim();
                    if (string.IsNullOrWhiteSpace(trimmed)) continue;

                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = trimmed;
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
