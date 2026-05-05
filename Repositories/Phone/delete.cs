using Npgsql;
using PhoneApp.Models;

namespace PhoneApp.Repositories.PhoneRepository
{
    public static class PhoneDelete
    {
        public static bool Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM phones WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}