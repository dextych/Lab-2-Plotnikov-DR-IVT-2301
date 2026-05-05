using Npgsql;
using PhoneApp.Classes;
using PhoneApp.Models;

namespace PhoneApp.Repositories.ButtonPhoneRepository
{
    public static class ButtonPhoneAddContact
    {
        public static void AddContact(int buttonPhoneId, string contactName, string contactNumber)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = "INSERT INTO contacts (buttonphone_id, contact_name, contact_number) VALUES (@id, @name, @number)";
                    cmd.Parameters.AddWithValue("@id", buttonPhoneId);
                    cmd.Parameters.AddWithValue("@name", contactName);
                    cmd.Parameters.AddWithValue("@number", contactNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}