namespace Kursach.Services;

using System.Globalization;
using System.Text.Json;

public class AppSettings {
    public string Theme { get; set; } = "light";
    public float TableFontSize { get; set; } = 10f;
    public int DecimalPlaces { get; set; } = 0;
    public bool UseThousandsSeparator { get; set; } = true;
    public bool ShowIdColumn { get; set; } = true;
    public bool ConfirmDelete { get; set; } = true;
    public int DefaultYear { get; set; } = 2025;
    public int DefaultQuarter { get; set; } = 0;
    public string ChartColor { get; set; } = "#2E6DB4";
    public bool ShowChart { get; set; } = true;
    public bool AutoLoadOnStart { get; set; } = true;
    public string LastCsvFolder { get; set; } = string.Empty;

    public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    private static string FilePath {
        get {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Kursach");
            return Path.Combine(folder, "settings.json");
        }
    }

    public bool IsDark => string.Equals(Theme, "dark", StringComparison.OrdinalIgnoreCase);

    public static AppSettings Load() {
        try {
            if (File.Exists(FilePath)) {
                string json = File.ReadAllText(FilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json);
                if (loaded is not null) {
                    return loaded;
                }
            }
        }
        catch (Exception ex) {
            MessageBox.Show(
                "Не удалось прочитать файл настроек, применены значения по умолчанию.\n" + ex.Message,
                "Настройки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        return new AppSettings();
    }

    public bool Save() {
        try {
            string? folder = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(folder)) {
                Directory.CreateDirectory(folder);
            }
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
            return true;
        }
        catch (Exception ex) {
            MessageBox.Show(
                "Не удалось сохранить файл настроек.\n" + ex.Message,
                "Настройки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }
    }

    public AppSettings Clone() {
        return new AppSettings {
            Theme = Theme,
            TableFontSize = TableFontSize,
            DecimalPlaces = DecimalPlaces,
            UseThousandsSeparator = UseThousandsSeparator,
            ShowIdColumn = ShowIdColumn,
            ConfirmDelete = ConfirmDelete,
            DefaultYear = DefaultYear,
            DefaultQuarter = DefaultQuarter,
            ChartColor = ChartColor,
            ShowChart = ShowChart,
            AutoLoadOnStart = AutoLoadOnStart,
            LastCsvFolder = LastCsvFolder
        };
    }

    public void CopyFrom(AppSettings other) {
        Theme = other.Theme;
        TableFontSize = other.TableFontSize;
        DecimalPlaces = other.DecimalPlaces;
        UseThousandsSeparator = other.UseThousandsSeparator;
        ShowIdColumn = other.ShowIdColumn;
        ConfirmDelete = other.ConfirmDelete;
        DefaultYear = other.DefaultYear;
        DefaultQuarter = other.DefaultQuarter;
        ChartColor = other.ChartColor;
        ShowChart = other.ShowChart;
        AutoLoadOnStart = other.AutoLoadOnStart;
        LastCsvFolder = other.LastCsvFolder;
    }

    public string PriceFormat => (UseThousandsSeparator ? "N" : "F") + DecimalPlaces.ToString();

    public string FormatPrice(decimal value) {
        return value.ToString(PriceFormat, Culture);
    }

    public Color ChartColorValue {
        get {
            try {
                return ColorTranslator.FromHtml(ChartColor);
            }
            catch {
                return Color.FromArgb(0x2E, 0x6D, 0xB4);
            }
        }
    }
}
