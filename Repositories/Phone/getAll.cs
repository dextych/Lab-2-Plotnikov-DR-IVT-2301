using System.Collections.Generic;
using Npgsql;
using PhoneApp.Models;

namespace PhoneApp.Repositories.PhoneRepository
{
    public static class PhoneReadAll
    {
        public static List<(int id, string type, string model, string number, decimal balance)> GetAll()
        {
            var phones = new List<(int, string, string, string, decimal)>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, type, model, number, balance FROM phones";
                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        phones.Add((
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetDecimal(4)
                        ));
                    }
                }
            }
            return phones;
        }
    }
}