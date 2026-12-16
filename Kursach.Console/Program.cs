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
        (List<RealEstateObject> spsObj, string msg ) = await db.GetRecordsAsync("Москва", 2025, "0", "residential_secondary");
        CalculationAggregatedIndicators indicator = new CalculationAggregatedIndicators();
        Console.WriteLine($"Средняя стомость: {indicator.AvagePrice(spsObj)}");
        var (r, e) = await db.GetAveragePriceCountryAsync(2024, "0", "residential_primary");
        Console.WriteLine($"Средняя стомостьквадратного метра в России за год: {(int)r}руб.");
    }
}