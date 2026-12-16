using Kursach.Core;
using DotNetEnv;

public class Program {
    private static async Task Main(string[] args) {
        Env.Load();
        string host = Env.GetString("DB_HOST", "localhost");
        int port = Env.GetInt("DB_PORT", 3306);
        string dbName = Env.GetString("DB_NAME", "");
        string user = Env.GetString("DB_USER", "");
        string password = Env.GetString("DB_PASSWORD", "");

        string connectionString = $"Server={host};Port={port};Database={dbName};Uid={user};Pwd={password};";

        var db = new DBmanager(connectionString);
        List<RealEstateObject> sps = await db.GetRecord("Анапа", 2026, "1", "residential_rent");

        foreach (var item in sps) {
            Console.WriteLine(item.id);
        }

        RealEstateObject o = new RealEstateObject();
        o.location = "Анапа";
        o.location_type = "residential_rent";
        o.year = 2026;
        o.quarter = "1";
        o.indicator = "residential_rent";
        o.price_unit = 999;
        (bool ok, string err) = await db.ChangeRecord(sps[0].id, o);
        if (!ok) {
            Console.WriteLine($"Не удалось изменить даные - {err}");
        }
        else {
            Console.WriteLine("Готово");
        }

    }
}