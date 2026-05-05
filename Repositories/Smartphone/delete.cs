using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.SmartphoneRepository
{
    public static class SmartphoneDelete
    {
        public static void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "DELETE FROM installed_apps WHERE smartphone_id = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "DELETE FROM smartphones WHERE id = @id";
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}