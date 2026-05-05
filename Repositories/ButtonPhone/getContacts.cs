using System.Collections.Generic;
using Npgsql;
using PhoneApp.Models;

namespace PhoneApp.Repositories.ButtonPhoneRepository
{
    public static class ButtonPhoneGetContacts
    {
        public static List<string> GetContacts(int buttonPhoneId)
        {
            var contacts = new List<string>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT contact_name, contact_number FROM contacts WHERE buttonphone_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", buttonPhoneId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            contacts.Add($"{reader.GetString(0)}: {reader.GetString(1)}");
                        }
                    }
                }
            }
            return contacts;
        }
    }
}