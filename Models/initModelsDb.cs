using Npgsql;

namespace PhoneApp.Models
{
    public static class DatabaseInitializer
    {
        public static void CreateTablesIfNotExists()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string createPhones = @"
                    CREATE TABLE IF NOT EXISTS phones (
                        id SERIAL PRIMARY KEY,
                        type VARCHAR(20) NOT NULL,
                        model VARCHAR(100) NOT NULL,
                        number VARCHAR(20) NOT NULL UNIQUE,
                        balance DECIMAL(10,2) DEFAULT 0
                    );";

                string createSmartphones = @"
                    CREATE TABLE IF NOT EXISTS smartphones (
                        id INTEGER PRIMARY KEY REFERENCES phones(id) ON DELETE CASCADE,
                        internet_traffic DECIMAL(10,2) DEFAULT 5000
                    );";

                string createInstalledApps = @"
                    CREATE TABLE IF NOT EXISTS installed_apps (
                        smartphone_id INTEGER REFERENCES smartphones(id) ON DELETE CASCADE,
                        app_name VARCHAR(100) NOT NULL,
                        PRIMARY KEY (smartphone_id, app_name)
                    );";

                string createButtonPhones = @"
                    CREATE TABLE IF NOT EXISTS buttonphones (
                        id INTEGER PRIMARY KEY REFERENCES phones(id) ON DELETE CASCADE
                    );";

                string createContacts = @"
                    CREATE TABLE IF NOT EXISTS contacts (
                        buttonphone_id INTEGER REFERENCES buttonphones(id) ON DELETE CASCADE,
                        contact_name VARCHAR(100) NOT NULL,
                        contact_number VARCHAR(20) NOT NULL,
                        PRIMARY KEY (buttonphone_id, contact_name, contact_number)
                    );";

                using (var cmd = new NpgsqlCommand(createPhones, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new NpgsqlCommand(createSmartphones, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new NpgsqlCommand(createInstalledApps, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new NpgsqlCommand(createButtonPhones, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new NpgsqlCommand(createContacts, conn)) cmd.ExecuteNonQuery();
            }
        }
    }
}