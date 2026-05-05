using Npgsql;
using PhoneApp.Models;

namespace PhoneApp.Repositories.PhoneRepository
{
    public static class PhoneReadById
    {
        public static (int id, string type, string model, string number, decimal balance)? GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, type, model, number, balance FROM phones WHERE id = @id";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3),
                                reader.GetDecimal(4)
                            );
                        }
                    }
                }
            }
            return null;
        }
    }
}