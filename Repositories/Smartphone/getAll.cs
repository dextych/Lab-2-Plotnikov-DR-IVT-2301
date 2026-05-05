using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.SmartphoneRepository
{
    public static class SmartphoneRead
    {
        public static Smartphone GetById(int id, string model, string number, decimal balance)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                Smartphone sp = new Smartphone(model, number, balance, 0);
                sp.Id = id;

                using (var cmd = new NpgsqlCommand("SELECT internet_traffic FROM smartphones WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    var result = cmd.ExecuteScalar();
                    if (result != null) sp.InternetTraffic = System.Convert.ToDouble(result);
                }

                sp.InstalledApps = SmartphoneGetApps.GetApps(id);
                return sp;
            }
        }
    }
}