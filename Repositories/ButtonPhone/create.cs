using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.ButtonPhoneRepository
{
    public static class ButtonPhoneCreate
    {
        public static void Create(int phoneId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "INSERT INTO buttonphones (id) VALUES (@id)";
                    cmd.Parameters.AddWithValue("@id", phoneId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}