using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.SmartphoneRepository
{
    public static class SmartphoneUpdate
    {
        public static void Update(Smartphone smartphone)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "UPDATE smartphones SET internet_traffic = @traffic WHERE id = @id";
                    cmd.Parameters.AddWithValue("@id", smartphone.Id);
                    cmd.Parameters.AddWithValue("@traffic", smartphone.InternetTraffic);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}