using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TrainingWorkshopSystem.Models;

namespace TrainingWorkshopSystem.Data
{
    public class LearnerRepository : IRepository<Learner>
    {
        public List<Learner> GetAll()
        {
            var result = new List<Learner>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "SELECT LearnerId, FirstName, LastName, Email, Phone, DateOfBirth, CreatedAt " +
                "FROM Learners ORDER BY LastName, FirstName;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                result.Add(Map(r));
            return result;
        }

        public Learner GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "SELECT LearnerId, FirstName, LastName, Email, Phone, DateOfBirth, CreatedAt " +
                "FROM Learners WHERE LearnerId = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public int Add(Learner l)
        {
            l.Validate();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "INSERT INTO Learners (FirstName, LastName, Email, Phone, DateOfBirth) " +
                "OUTPUT INSERTED.LearnerId " +
                "VALUES (@fn, @ln, @em, @ph, @dob);";
            cmd.Parameters.AddWithValue("@fn", l.FirstName);
            cmd.Parameters.AddWithValue("@ln", l.LastName);
            cmd.Parameters.AddWithValue("@em", l.Email);
            cmd.Parameters.AddWithValue("@ph", (object)l.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dob",
                l.DateOfBirth.HasValue ? (object)l.DateOfBirth.Value : DBNull.Value);
            return (int)cmd.ExecuteScalar();
        }

        public void Update(Learner l)
        {
            l.Validate();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "UPDATE Learners SET FirstName=@fn, LastName=@ln, Email=@em, " +
                "Phone=@ph, DateOfBirth=@dob WHERE LearnerId=@id;";
            cmd.Parameters.AddWithValue("@fn", l.FirstName);
            cmd.Parameters.AddWithValue("@ln", l.LastName);
            cmd.Parameters.AddWithValue("@em", l.Email);
            cmd.Parameters.AddWithValue("@ph", (object)l.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dob",
                l.DateOfBirth.HasValue ? (object)l.DateOfBirth.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@id", l.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Learners WHERE LearnerId=@id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public int Count()
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Learners;";
            return (int)cmd.ExecuteScalar();
        }

        private static Learner Map(SqlDataReader r) => new Learner
        {
            Id = r.GetInt32(0),
            FirstName = r.GetString(1),
            LastName = r.GetString(2),
            Email = r.GetString(3),
            Phone = r.IsDBNull(4) ? string.Empty : r.GetString(4),
            DateOfBirth = r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5),
            CreatedAt = r.GetDateTime(6)
        };
    }
}
