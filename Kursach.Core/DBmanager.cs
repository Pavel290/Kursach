namespace Kursach.Core;

using System.Data;
using System.Formats.Asn1;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using MySqlConnector;
public class DBmanager {
    string StringConnect { get; set; } = string.Empty;
    public DBmanager(string stringConnect) {
        this.StringConnect = stringConnect;
    }
    // public async Task<List<RealEstateObject>> GetRecord(string location, int year, string quarter, string indicator) {

    //     var result = new List<RealEstateObject>();

    //     const string sql = """
    //     SELECT `id`, `location`, `price_unit`, `location_type`, `year`, `quarter`, `indicator`
    //     FROM `PriceObservations`
    //     WHERE `location` = @location
    //       AND `year` = @year
    //       AND `quarter` = @quarter
    //       AND `indicator` = @indicator;
    //     """;

    //     await using var connection = new MySqlConnection(StringConnect);
    //     await connection.OpenAsync();

    //     await using var command = new MySqlCommand(sql, connection);

    //     command.Parameters.Add("@location", MySqlDbType.VarChar).Value = location;
    //     command.Parameters.Add("@year", MySqlDbType.Int32).Value = year;
    //     command.Parameters.Add("@quarter", MySqlDbType.VarChar).Value = quarter;
    //     command.Parameters.Add("@indicator", MySqlDbType.VarChar).Value = indicator;

    //     await using var reader = await command.ExecuteReaderAsync();

    //     int id = reader.GetOrdinal("id");
    //     int locationOrdinal = reader.GetOrdinal("location");
    //     int priceOrdinal = reader.GetOrdinal("price_unit");
    //     int locationTypeOrdinal = reader.GetOrdinal("location_type");
    //     int yearOrdinal = reader.GetOrdinal("year");
    //     int quarterOrdinal = reader.GetOrdinal("quarter");
    //     int indicatorOrdinal = reader.GetOrdinal("indicator");

    //     while (await reader.ReadAsync()) {
    //         result.Add(new RealEstateObject {
    //             id = reader.GetInt32(id),
    //             location = reader.GetString(locationOrdinal),
    //             price_unit = reader.GetDecimal(priceOrdinal),
    //             location_type = reader.GetString(locationTypeOrdinal),
    //             year = reader.GetInt32(yearOrdinal),
    //             quarter = reader.GetString(quarterOrdinal),
    //             indicator = reader.GetString(indicatorOrdinal)
    //         });
    //     }

    //     return result;
    // }
    public async Task<(bool result, string err)> SaveRecord(string location, string location_type, int year, string quarter, string indicator, decimal price_unit) {
        const string sql = "INSERT INTO priceobservations (location, location_type, year, quarter, indicator, price_unit) VALUES (@location, @location_type, @year, @quarter, @indicator, @price_unit);";
        try {
            await using var connection = new MySqlConnection(StringConnect);
            await connection.OpenAsync();
            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue(@"location", location);
            command.Parameters.AddWithValue(@"location_type", location_type);
            command.Parameters.AddWithValue(@"year", year);
            command.Parameters.AddWithValue(@"quarter", quarter);
            command.Parameters.AddWithValue(@"indicator", indicator);
            command.Parameters.AddWithValue(@"price_unit", price_unit);

            int affeted = await command.ExecuteNonQueryAsync();
            if (affeted == 0) {
                return (false, "Запись не была добавлена");
            }
            return (true, string.Empty);
        }
        catch (MySqlException ex) {
            return (false, $"Ошибка MySql{ex.Message}");
        }
        catch (Exception ex) {
            return (false, $"Ошибка {ex.Message}");
        }
    }

    public async Task<(bool result, string err)> ChangeRecord(int idOldObject, RealEstateObject newObject) {
        const string sql = @"UPDATE priceobservations SET location = @location, location_type = @location_type, year = @year, quarter = @quarter, indicator = @indicator, price_unit = @price_unit WHERE id = @id";
        try {
            await using var connection = new MySqlConnection(StringConnect);
            await connection.OpenAsync();
            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue(@"id", idOldObject);
            command.Parameters.AddWithValue(@"location", newObject.location);
            command.Parameters.AddWithValue(@"location_type", newObject.location_type);
            command.Parameters.AddWithValue(@"year", newObject.year);
            command.Parameters.AddWithValue(@"quarter", newObject.quarter);
            command.Parameters.AddWithValue(@"indicator", newObject.indicator);
            command.Parameters.AddWithValue(@"price_unit", newObject.price_unit);

            int affeted = await command.ExecuteNonQueryAsync();
            if (affeted == 0) {
                return (false, "Запись не была извлечена");
            }
            return (true, string.Empty);
        }
        catch (MySqlException ex) {
            return (false, $"Ошибка MySql {ex.Message}");
        }
        catch (Exception ex) {
            return (false, $"Ошибка {ex.Message}");
        }
    }

    public async Task<(bool result, string err)> GetValueAsync(int idOldObject, RealEstateObject newObject) {
        const string sql = @"UPDATE priceobservations SET location = @location, location_type = @location_type, year = @year, quarter = @quarter, indicator = @indicator, price_unit = @price_unit WHERE id = @id";
        try {
            await using var connection = new MySqlConnection(StringConnect);
            await connection.OpenAsync();
            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue(@"id", idOldObject);
            command.Parameters.AddWithValue(@"location", newObject.location);
            command.Parameters.AddWithValue(@"location_type", newObject.location_type);
            command.Parameters.AddWithValue(@"year", newObject.year);
            command.Parameters.AddWithValue(@"quarter", newObject.quarter);
            command.Parameters.AddWithValue(@"indicator", newObject.indicator);
            command.Parameters.AddWithValue(@"price_unit", newObject.price_unit);

            int affeted = await command.ExecuteNonQueryAsync();
            if (affeted == 0) {
                return (false, "Запись не была извлечена");
            }
            return (true, string.Empty);
        }
        catch (MySqlException ex) {
            return (false, $"Ошибка MySql {ex.Message}");
        }
        catch (Exception ex) {
            return (false, $"Ошибка {ex.Message}");
        }
    }
    public async Task<(List<RealEstateObject>, string error)> GetRecordsAsync(string location, int year, string quarter, string indicator) {
        string quaterCondition = quarter == "0" ? "`quarter` IN (1,2,3,4)" : "`quarter` = @quarter";

        var listObject = new List<RealEstateObject>();

        try {
            string sql = $"""
        SELECT `id`, `location`, `price_unit`, `location_type`, `year`, `quarter`, `indicator`
        FROM `PriceObservations`
        WHERE `location` = @location
          AND `year` = @year
          AND `quarter` = {quaterCondition}
          AND `indicator` = @indicator;
        """;

            await using var connection = new MySqlConnection(StringConnect);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);

            command.Parameters.Add("@location", MySqlDbType.VarChar).Value = location;
            command.Parameters.Add("@year", MySqlDbType.Int32).Value = year;
            command.Parameters.Add("@indicator", MySqlDbType.VarChar).Value = indicator;

            if (quarter != "0") {
                command.Parameters.Add("@quarter", MySqlDbType.VarChar).Value = quarter;
            }

            await using var reader = await command.ExecuteReaderAsync();

            int id = reader.GetOrdinal("id");
            int locationOrdinal = reader.GetOrdinal("location");
            int priceOrdinal = reader.GetOrdinal("price_unit");
            int locationTypeOrdinal = reader.GetOrdinal("location_type");
            int yearOrdinal = reader.GetOrdinal("year");
            int quarterOrdinal = reader.GetOrdinal("quarter");
            int indicatorOrdinal = reader.GetOrdinal("indicator");

            while (await reader.ReadAsync()) {
                listObject.Add(new RealEstateObject {
                    id = reader.GetInt32(id),
                    location = reader.GetString(locationOrdinal),
                    price_unit = reader.GetDecimal(priceOrdinal),
                    location_type = reader.GetString(locationTypeOrdinal),
                    year = reader.GetInt32(yearOrdinal),
                    quarter = reader.GetString(quarterOrdinal),
                    indicator = reader.GetString(indicatorOrdinal)
                });
            }

            return (listObject, string.Empty);
        }
        catch (MySqlException ex) {
            return (null, $"Ошибка MySql: {ex}");
        }
        catch (SystemException ex) {
            return (null, $"Ошибка: {ex}");
        }
    }

    public async Task<(decimal?, string error)> GetAveragePriceCountryAsync(int year, string quarter, string indicator) {
        string quaterCondition = quarter == "0" ? "`quarter` IN (1,2,3,4)" : "`quarter` = @quarter";

        try {
            string sql = $"""
                SELECT AVG(`price_unit`)
                FROM `PriceObservations`
                WHERE `year` = @year
                AND {quaterCondition}
                AND `indicator` = @indicator;
            """;

            await using var connection = new MySqlConnection(StringConnect);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.Add("@year", MySqlDbType.Int32).Value = year;
            command.Parameters.Add("@indicator", MySqlDbType.VarChar).Value = indicator;

            if (quarter != "0") {
                command.Parameters.Add("@quarter", MySqlDbType.VarChar).Value = quarter;
            }

            object? objectAVG = await command.ExecuteScalarAsync();
            decimal? value = objectAVG is DBNull ? null : Convert.ToDecimal(objectAVG, CultureInfo.InvariantCulture);

            return (value, string.Empty);
        }
        catch (MySqlException ex) {
            return (null, $"Ошибка MySql: {ex}");
        }
        catch (SystemException ex) {
            return (null, $"Ошибка: {ex}");
        }
    }

    public async Task<(List<RealEstateObject>, string error)> GetAllRecordsAsync() {
        var listObject = new List<RealEstateObject>();

        const string sql = """
            SELECT `id`, `location`, `price_unit`, `location_type`, `year`, `quarter`, `indicator`
            FROM `PriceObservations`
            ORDER BY `location`, `indicator`, `year`, `quarter`;
            """;

        try {
            await using var connection = new MySqlConnection(StringConnect);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            int id = reader.GetOrdinal("id");
            int locationOrdinal = reader.GetOrdinal("location");
            int priceOrdinal = reader.GetOrdinal("price_unit");
            int locationTypeOrdinal = reader.GetOrdinal("location_type");
            int yearOrdinal = reader.GetOrdinal("year");
            int quarterOrdinal = reader.GetOrdinal("quarter");
            int indicatorOrdinal = reader.GetOrdinal("indicator");

            while (await reader.ReadAsync()) {
                listObject.Add(new RealEstateObject {
                    id = reader.GetInt32(id),
                    location = reader.GetString(locationOrdinal),
                    price_unit = reader.GetDecimal(priceOrdinal),
                    location_type = reader.GetString(locationTypeOrdinal),
                    year = reader.GetInt32(yearOrdinal),
                    quarter = reader.GetString(quarterOrdinal),
                    indicator = reader.GetString(indicatorOrdinal)
                });
            }

            return (listObject, string.Empty);
        }
        catch (MySqlException ex) {
            return (null, $"Ошибка MySql: {ex.Message}");
        }
        catch (SystemException ex) {
            return (null, $"Ошибка: {ex.Message}");
        }
    }

    public async Task<(bool result, string err)> DeleteRecordAsync(int id) {
        const string sql = "DELETE FROM priceobservations WHERE id = @id;";

        try {
            await using var connection = new MySqlConnection(StringConnect);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            int affected = await command.ExecuteNonQueryAsync();
            if (affected == 0) {
                return (false, "Запись не была удалена");
            }
            return (true, string.Empty);
        }
        catch (MySqlException ex) {
            return (false, $"Ошибка MySql: {ex.Message}");
        }
        catch (Exception ex) {
            return (false, $"Ошибка: {ex.Message}");
        }
    }
}
