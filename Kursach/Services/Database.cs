namespace Kursach.Services;

using DotNetEnv;
using Kursach.Core;
using MySqlConnector;

public static class Database {
    private static DBmanager? manager;

    public static DBmanager Manager => manager ??= new DBmanager(BuildConnectionString());

    public static string BuildConnectionString() {
        Env.Load();

        var builder = new MySqlConnectionStringBuilder {
            Server = Env.GetString("DB_HOST", "localhost"),
            Port = (uint)Env.GetInt("DB_PORT", 3306),
            Database = Env.GetString("DB_NAME", string.Empty),
            UserID = Env.GetString("DB_USER", string.Empty),
            Password = Env.GetString("DB_PASSWORD", string.Empty)
        };

        return builder.ConnectionString;
    }

    public static (bool ok, string message) ValidateConfiguration() {
        try {
            Env.Load();
            string database = Env.GetString("DB_NAME", string.Empty);
            string user = Env.GetString("DB_USER", string.Empty);

            if (string.IsNullOrEmpty(database) || string.IsNullOrEmpty(user)) {
                return (false,
                    "Не найдены параметры подключения к базе данных.\n" +
                    "Создайте рядом с проектом файл .env со строками:\n" +
                    "DB_HOST=localhost\nDB_PORT=3306\nDB_NAME=...\nDB_USER=...\nDB_PASSWORD=...");
            }

            return (true, string.Empty);
        }
        catch (Exception ex) {
            return (false, "Ошибка чтения файла .env: " + ex.Message);
        }
    }
}
