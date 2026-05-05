using Npgsql;
using PhoneApp.Models;
using PhoneApp.Classes;

namespace PhoneApp.Repositories.PhoneRepository
{
    public static class PhoneCreate
    {
        public static int Create(Phone phone, string phoneType)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "INSERT INTO phones (type, model, number, balance) VALUES (@type, @model, @number, @balance) RETURNING id";
                    cmd.Parameters.AddWithValue("@type", phoneType);
                    cmd.Parameters.AddWithValue("@model", phone.Model);
                    cmd.Parameters.AddWithValue("@number", phone.Number);
                    cmd.Parameters.AddWithValue("@balance", phone.Balance);

                    int id = (int)cmd.ExecuteScalar();
                    return id;
                }
            }
        }
    }
}