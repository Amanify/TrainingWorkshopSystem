using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TrainingWorkshopSystem.Models;

namespace TrainingWorkshopSystem.Data
{
    public class EnrolmentRepository : IRepository<Enrolment>
    {
        private const string SelectSql =
            "SELECT e.EnrolmentId, e.LearnerId, e.SessionId, e.EnrolledAt, e.Status, " +
            "       l.FirstName + ' ' + l.LastName AS LearnerName, l.Email, " +
            "       w.Title, s.SessionDate " +
            "FROM Enrolments e " +
            "INNER JOIN Learners l ON l.LearnerId = e.LearnerId " +
            "INNER JOIN WorkshopSessions s ON s.SessionId = e.SessionId " +
            "INNER JOIN Workshops w ON w.WorkshopId = s.WorkshopId ";

        public List<Enrolment> GetAll()
        {
            var list = new List<Enrolment>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = SelectSql + "ORDER BY e.EnrolledAt DESC;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public List<Enrolment> GetBySession(int sessionId)
        {
            var list = new List<Enrolment>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = SelectSql + "WHERE e.SessionId = @sid ORDER BY l.LastName;";
            cmd.Parameters.AddWithValue("@sid", sessionId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Enrolment GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = SelectSql + "WHERE e.EnrolmentId = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        /// <summary>
        /// Creates an enrolment after enforcing two business rules:
        /// 1. The session is not full.
        /// 2. The same learner is not enrolled in the same session twice.
        /// Both checks happen inside a transaction to avoid race conditions.
        /// </summary>
        public int Add(Enrolment e)
        {
            e.Validate();

            using var conn = DatabaseHelper.GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                // Duplicate check
                using (var dup = conn.CreateCommand())
                {
                    dup.Transaction = tx;
                    dup.CommandText =
                        "SELECT COUNT(*) FROM Enrolments " +
                        "WHERE LearnerId=@lid AND SessionId=@sid;";
                    dup.Parameters.AddWithValue("@lid", e.LearnerId);
                    dup.Parameters.AddWithValue("@sid", e.SessionId);
                    if ((int)dup.ExecuteScalar() > 0)
                        throw new InvalidOperationException(
                            "This learner is already enrolled in the selected session.");
                }

                // Capacity check
                int capacity, enrolled;
                using (var cap = conn.CreateCommand())
                {
                    cap.Transaction = tx;
                    cap.CommandText =
                        "SELECT Capacity, " +
                        "(SELECT COUNT(*) FROM Enrolments x WHERE x.SessionId = s.SessionId) " +
                        "FROM WorkshopSessions s WHERE s.SessionId = @sid;";
                    cap.Parameters.AddWithValue("@sid", e.SessionId);
                    using var r = cap.ExecuteReader();
                    if (!r.Read())
                        throw new InvalidOperationException("Selected session no longer exists.");
                    capacity = r.GetInt32(0);
                    enrolled = r.GetInt32(1);
                }

                if (enrolled >= capacity)
                    throw new InvalidOperationException(
                        $"This session is full ({enrolled}/{capacity}). " +
                        "Please choose another session.");

                int newId;
                using (var ins = conn.CreateCommand())
                {
                    ins.Transaction = tx;
                    ins.CommandText =
                        "INSERT INTO Enrolments (LearnerId, SessionId, Status) " +
                        "OUTPUT INSERTED.EnrolmentId " +
                        "VALUES (@lid, @sid, @st);";
                    ins.Parameters.AddWithValue("@lid", e.LearnerId);
                    ins.Parameters.AddWithValue("@sid", e.SessionId);
                    ins.Parameters.AddWithValue("@st",
                        string.IsNullOrWhiteSpace(e.Status) ? "Confirmed" : e.Status);
                    newId = (int)ins.ExecuteScalar();
                }

                tx.Commit();
                return newId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void Update(Enrolment e)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "UPDATE Enrolments SET Status=@st WHERE EnrolmentId=@id;";
            cmd.Parameters.AddWithValue("@st",
                string.IsNullOrWhiteSpace(e.Status) ? "Confirmed" : e.Status);
            cmd.Parameters.AddWithValue("@id", e.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Enrolments WHERE EnrolmentId=@id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public int Count()
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Enrolments;";
            return (int)cmd.ExecuteScalar();
        }

        private static Enrolment Map(SqlDataReader r) => new Enrolment
        {
            Id = r.GetInt32(0),
            LearnerId = r.GetInt32(1),
            SessionId = r.GetInt32(2),
            EnrolledAt = r.GetDateTime(3),
            Status = r.GetString(4),
            LearnerName = r.GetString(5),
            LearnerEmail = r.GetString(6),
            WorkshopTitle = r.GetString(7),
            SessionDate = r.GetDateTime(8)
        };
    }
}
