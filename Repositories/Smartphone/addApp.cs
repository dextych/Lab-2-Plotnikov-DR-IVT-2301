using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.SmartphoneRepository
{
    public static class SmartphoneAddApp
    {
        public static void AddApp(int smartphoneId, string appName)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "INSERT INTO installed_apps (smartphone_id, app_name) VALUES (@id, @app)";
                    cmd.Parameters.AddWithValue("@id", smartphoneId);
                    cmd.Parameters.AddWithValue("@app", appName);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}