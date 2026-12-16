namespace Kursach.Core;

using MySqlConnector;
using System.Globalization;
using System.Text.RegularExpressions;
using DotNetEnv;
using System.Text;
using Microsoft.VisualBasic.FileIO;

public class Loader {
    private string pathFile;
    public Loader(string pathFile) {
        this.pathFile = pathFile;
    }
    public async Task<(bool, string)> LoadCsv() {

        try {
            Env.Load();
            var builder = new MySqlConnectionStringBuilder {
                Server = Env.GetString("DB_HOST", "localhost"),
                Port = (uint)Env.GetInt("DB_PORT", 3306),
                Database = Env.GetString("DB_NAME", ""),
                UserID = Env.GetString("DB_USER", ""),
                Password = Env.GetString("DB_PASSWORD", "")
            };

            await ImportCsv(builder.ConnectionString);

            return (true, "файл инмпортирован");
        }
        catch (System.Exception ex) {
            return (false, $"Ошибка импорта: {ex}");
        }
    }

    private async Task ImportCsv(string connectionString) {
        if (!File.Exists(pathFile)) {
            throw new FileNotFoundException($"Файл не найден: {pathFile}");
        }

        using var parser = new TextFieldParser(pathFile, Encoding.UTF8) {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = true
        };

        parser.SetDelimiters(";");

        string[] headers = parser.ReadFields()
            ?? throw new InvalidOperationException("В CSV отсутствует строка заголовков.");

        int locationIndex = Array.IndexOf(headers, "Локация");
        int typeIndex = Array.IndexOf(headers, "Тип");

        if (locationIndex < 0 || typeIndex < 0) {
            throw new InvalidOperationException(
                "В CSV должны быть столбцы «Локация» и «Тип».");
        }

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO `PriceObservations`
                (`location`, `location_type`, `year`, `quarter`, `indicator`, `price_unit`)
            VALUES
                (@location, @location_type, @year, @quarter, @indicator, @price);
            """;

        command.Parameters.Add("@location", MySqlDbType.VarChar);
        command.Parameters.Add("@location_type", MySqlDbType.VarChar);
        command.Parameters.Add("@year", MySqlDbType.UInt16);
        command.Parameters.Add("@quarter", MySqlDbType.VarChar);
        command.Parameters.Add("@indicator", MySqlDbType.VarChar);
        command.Parameters.Add("@price", MySqlDbType.Decimal);

        int inserted = 0;
        int skipped = 0;
        var columnPattern = new Regex(@"^(\d{4})_Q([1-4])_(.+)$");

        while (!parser.EndOfData) {
            string[] fields = parser.ReadFields();

            if (fields.Length != headers.Length) {
                throw new InvalidOperationException(
                    $"В файле {Path.GetFileName(pathFile)} количество значений в строке не совпадает с количеством заголовков.");
            }

            string location = fields[locationIndex].Trim();
            string locationType = fields[typeIndex].Trim();

            if (location.Length == 0) {
                continue;
            }

            for (int i = 0; i < headers.Length; i++) {
                Match match = columnPattern.Match(headers[i]);

                if (!match.Success) {
                    continue;
                }

                string? indicator = GetIndicator(match.Groups[3].Value);

                if (indicator is null) {
                    skipped++;
                    continue;
                }

                string rawPrice = fields[i].Trim();

                if (rawPrice.Length == 0) {
                    continue;
                }

                if (!decimal.TryParse(
                    rawPrice,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal price)) {
                    throw new FormatException(
                        $"Некорректное значение «{rawPrice}» в файле {Path.GetFileName(pathFile)}.");
                }

                command.Parameters["@location"].Value = location;
                command.Parameters["@location_type"].Value = locationType;
                command.Parameters["@year"].Value = ushort.Parse(
                    match.Groups[1].Value,
                    CultureInfo.InvariantCulture);
                command.Parameters["@quarter"].Value = match.Groups[2].Value;
                command.Parameters["@indicator"].Value = indicator;
                command.Parameters["@price"].Value = price;

                await command.ExecuteNonQueryAsync();
                inserted++;
            }
        }

        await transaction.CommitAsync();

        Console.WriteLine(
            $"{Path.GetFileName(pathFile)}: добавлено записей {inserted}, пропущено значений {skipped}.");
    }

    private static string? GetIndicator(string columnName) {
        return columnName switch {
            "Первичка" => "residential_primary",
            "Вторичка" => "residential_secondary",
            "Аренда" => "residential_rent",
            "Торговая_м2" => "commercial_retail",
            "Офис_ПСН_м2" => "commercial_office",
            "Аренда_м2_мес" => "commercial_rent",
            _ => null
        };
    }
}
