using Npgsql;
using PhoneApp.Models;
using PhoneApp.Classes;

namespace PhoneApp.Repositories.PhoneRepository
{
    public static class PhoneUpdate
    {
        public static bool Update(Phone phone)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "UPDATE phones SET model = @model, number = @number, balance = @balance WHERE id = @id";
                    cmd.Parameters.AddWithValue("@id", phone.Id);
                    cmd.Parameters.AddWithValue("@model", phone.Model);
                    cmd.Parameters.AddWithValue("@number", phone.Number);
                    cmd.Parameters.AddWithValue("@balance", phone.Balance);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}