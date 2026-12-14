namespace Kursach.Core;

using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using MySqlConnector;
public class DBmanager {
    string StringConnect { get; set; } = string.Empty;
    public DBmanager(string stringConnect) {
        this.StringConnect = stringConnect;
    }
    public async Task<List<RealEstateObject>> GetRecord(string location, int year, string quarter, string indicator) {

        var result = new List<RealEstateObject>();

        const string sql = """
        SELECT `location`, `price_unit`, `location_type`, `year`, `quarter`, `indicator`
        FROM `PriceObservations`
        WHERE `location` = @location
          AND `year` = @year
          AND `quarter` = @quarter
          AND `indicator` = @indicator;
        """;

        await using var connection = new MySqlConnection(StringConnect);
        await connection.OpenAsync();

        await using var command = new MySqlCommand(sql, connection);

        command.Parameters.Add("@location", MySqlDbType.VarChar).Value = location;
        command.Parameters.Add("@year", MySqlDbType.Int32).Value = year;
        command.Parameters.Add("@quarter", MySqlDbType.VarChar).Value = quarter;
        command.Parameters.Add("@indicator", MySqlDbType.VarChar).Value = indicator;

        await using var reader = await command.ExecuteReaderAsync();

        int locationOrdinal = reader.GetOrdinal("location");
        int priceOrdinal = reader.GetOrdinal("price_unit");
        int locationTypeOrdinal = reader.GetOrdinal("location_type");
        int yearOrdinal = reader.GetOrdinal("year");
        int quarterOrdinal = reader.GetOrdinal("quarter");
        int indicatorOrdinal = reader.GetOrdinal("indicator");

        while (await reader.ReadAsync()) {
            result.Add(new RealEstateObject {
                location = reader.GetString(locationOrdinal),
                price_unit = reader.GetDecimal(priceOrdinal),
                location_type = reader.GetString(locationTypeOrdinal),
                year = yearOrdinal,
                quarter = reader.GetString(quarterOrdinal),
                indicator = reader.GetString(indicatorOrdinal)
            });
        }

        return result;
    }
    public async Task<int> GetCount() {
        var realEstateObject = new List<RealEstateObject>();

        using (var connection = new MySqlConnection(this.StringConnect)) {
            await connection.OpenAsync();
            string sql = "SELECT * FROM priceobservations";
            using (var req = new MySqlCommand(sql, connection)) {
                using (var reader = await req.ExecuteReaderAsync()) {
                    while (await reader.ReadAsync()) {
                        realEstateObject.Add(new RealEstateObject {
                            price_unit = reader.GetInt32("price_unit")
                        });
                    }
                }
            }
        }
        return realEstateObject.Count;
    }
}