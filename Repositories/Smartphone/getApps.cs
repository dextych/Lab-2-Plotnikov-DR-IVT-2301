using System.Collections.Generic;
using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.SmartphoneRepository
{
    public static class SmartphoneGetApps
    {
        public static List<string> GetApps(int smartphoneId)
        {
            var apps = new List<string>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT app_name FROM installed_apps WHERE smartphone_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", smartphoneId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            apps.Add(reader.GetString(0));
                        }
                    }
                }
            }
            return apps;
        }
    }
}