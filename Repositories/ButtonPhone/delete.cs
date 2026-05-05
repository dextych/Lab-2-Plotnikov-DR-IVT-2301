using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.ButtonPhoneRepository
{
    public static class ButtonPhoneDelete
    {
        public static void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "DELETE FROM contacts WHERE buttonphone_id = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "DELETE FROM buttonphones WHERE id = @id";
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}