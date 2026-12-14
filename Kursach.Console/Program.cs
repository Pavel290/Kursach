using DotNetEnv;
using Kursach.Core;
public class Program
{
    private static async Task Main(string[] args)
    {
        Env.Load();
        string host = Env.GetString("DB_HOST", "localhost");
        int port = Env.GetInt("DB_PORT", 3306);
        string dbName = Env.GetString("DB_NAME", "");
        string user = Env.GetString("DB_USER", "");
        string password = Env.GetString("DB_PASSWORD", "");

        string connectionString = $"Server={host};Port={port};Database={dbName};Uid={user};Pwd={password};";

        var db = new DBmanager(connectionString);
        List<RealEstateObject> r = await db.GetRecord("Геленджик", 2025, "1", "residential_secondary");
        foreach (var item in r)
        {
            Console.WriteLine($"город: {item.location}; квартал: {item.quarter}; цена: {item.price_unit}");
        }
    }
}