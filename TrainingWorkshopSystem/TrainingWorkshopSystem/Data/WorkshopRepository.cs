using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TrainingWorkshopSystem.Models;

namespace TrainingWorkshopSystem.Data
{
    public class WorkshopRepository : IRepository<Workshop>
    {
        public List<Workshop> GetAll()
        {
            var list = new List<Workshop>();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "SELECT WorkshopId, Title, Description, Category, CreatedAt " +
                "FROM Workshops ORDER BY Title;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Workshop GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "SELECT WorkshopId, Title, Description, Category, CreatedAt " +
                "FROM Workshops WHERE WorkshopId=@id;";
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public int Add(Workshop w)
        {
            w.Validate();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "INSERT INTO Workshops (Title, Description, Category) " +
                "OUTPUT INSERTED.WorkshopId " +
                "VALUES (@t, @d, @c);";
            cmd.Parameters.AddWithValue("@t", w.Title);
            cmd.Parameters.AddWithValue("@d", (object)w.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@c", (object)w.Category ?? DBNull.Value);
            return (int)cmd.ExecuteScalar();
        }

        public void Update(Workshop w)
        {
            w.Validate();
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText =
                "UPDATE Workshops SET Title=@t, Description=@d, Category=@c " +
                "WHERE WorkshopId=@id;";
            cmd.Parameters.AddWithValue("@t", w.Title);
            cmd.Parameters.AddWithValue("@d", (object)w.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@c", (object)w.Category ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", w.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Workshops WHERE WorkshopId=@id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static Workshop Map(SqlDataReader r) => new Workshop
        {
            Id = r.GetInt32(0),
            Title = r.GetString(1),
            Description = r.IsDBNull(2) ? string.Empty : r.GetString(2),
            Category = r.IsDBNull(3) ? string.Empty : r.GetString(3),
            CreatedAt = r.GetDateTime(4)
        };
    }
}
