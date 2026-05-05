using Npgsql;
using PhoneApp.Models;
using PhoneApp.Classes;

namespace PhoneApp.Repositories.SmartphoneRepository
{
    public static class SmartphoneCreate
    {
        public static void Create(int phoneId, Smartphone smartphone)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "INSERT INTO smartphones (id, internet_traffic) VALUES (@id, @traffic)";
                    cmd.Parameters.AddWithValue("@id", phoneId);
                    cmd.Parameters.AddWithValue("@traffic", smartphone.InternetTraffic);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}