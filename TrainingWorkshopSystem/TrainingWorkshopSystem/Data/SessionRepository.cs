using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TrainingWorkshopSystem.Models;

namespace TrainingWorkshopSystem.Data
{
    public class SessionRepository : IRepository<WorkshopSession>
    {
        // Joins to workshop and counts enrolments so the UI can show "seats left".
        private const string SelectSql =
            "SELECT s.SessionId, s.WorkshopId, w.Title, s.SessionDate, s.Location, " +
            "       s.Trainer, s.Capacity, s.CreatedAt, " +
            "       (SELECT COUNT(*) FROM Enrolments e WHERE e.SessionId = s.SessionId) AS Enrolled " +
            "FROM WorkshopSessions s " +
            "INNER JOIN Workshops w ON w.WorkshopId = s.WorkshopId ";

        public List<WorkshopSession> GetAll()
        {
            var list = new List<WorkshopSession>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = SelectSql + "ORDER BY s.SessionDate;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public WorkshopSession GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = SelectSql + "WHERE s.SessionId = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public int Add(WorkshopSession s)
        {
            s.Validate();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "INSERT INTO WorkshopSessions (WorkshopId, SessionDate, Location, Trainer, Capacity) " +
                "OUTPUT INSERTED.SessionId " +
                "VALUES (@w, @d, @loc, @tr, @cap);";
            cmd.Parameters.AddWithValue("@w", s.WorkshopId);
            cmd.Parameters.AddWithValue("@d", s.SessionDate);
            cmd.Parameters.AddWithValue("@loc", (object)s.Location ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tr", (object)s.Trainer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cap", s.Capacity);
            return (int)cmd.ExecuteScalar();
        }

        public void Update(WorkshopSession s)
        {
            s.Validate();

            // Prevent reducing capacity below current enrolments.
            var current = GetById(s.Id);
            if (current != null && s.Capacity < current.EnrolledCount)
                throw new InvalidOperationException(
                    $"Cannot set capacity to {s.Capacity}: there are already " +
                    $"{current.EnrolledCount} learner(s) enrolled.");

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "UPDATE WorkshopSessions SET WorkshopId=@w, SessionDate=@d, Location=@loc, " +
                "Trainer=@tr, Capacity=@cap WHERE SessionId=@id;";
            cmd.Parameters.AddWithValue("@w", s.WorkshopId);
            cmd.Parameters.AddWithValue("@d", s.SessionDate);
            cmd.Parameters.AddWithValue("@loc", (object)s.Location ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tr", (object)s.Trainer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cap", s.Capacity);
            cmd.Parameters.AddWithValue("@id", s.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM WorkshopSessions WHERE SessionId=@id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public int Count()
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM WorkshopSessions;";
            return (int)cmd.ExecuteScalar();
        }

        private static WorkshopSession Map(SqlDataReader r) => new WorkshopSession
        {
            Id = r.GetInt32(0),
            WorkshopId = r.GetInt32(1),
            WorkshopTitle = r.GetString(2),
            SessionDate = r.GetDateTime(3),
            Location = r.IsDBNull(4) ? string.Empty : r.GetString(4),
            Trainer = r.IsDBNull(5) ? string.Empty : r.GetString(5),
            Capacity = r.GetInt32(6),
            CreatedAt = r.GetDateTime(7),
            EnrolledCount = r.GetInt32(8)
        };
    }
}
