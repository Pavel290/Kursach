namespace Kursach.Services;

public static class Catalog {
    public sealed record IndicatorInfo(string Code, string Title, string Unit);

    public static readonly IReadOnlyList<IndicatorInfo> Indicators = new List<IndicatorInfo> {
        new("residential_primary", "Первичка, жилая", "руб./м²"),
        new("residential_secondary", "Вторичка, жилая", "руб./м²"),
        new("residential_rent", "Аренда, жилая", "руб./м² в месяц"),
        new("commercial_retail", "Торговая недвижимость", "руб./м²"),
        new("commercial_office", "Офис, ПСН", "руб./м²"),
        new("commercial_rent", "Аренда, коммерческая", "руб./м² в месяц")
    };

    public static string IndicatorTitle(string? code) {
        foreach (var indicator in Indicators) {
            if (indicator.Code == code) {
                return indicator.Title;
            }
        }
        return code ?? string.Empty;
    }

    public static string IndicatorUnit(string? code) {
        foreach (var indicator in Indicators) {
            if (indicator.Code == code) {
                return indicator.Unit;
            }
        }
        return "руб.";
    }

    public static string QuarterTitle(string? quarter) {
        return quarter switch {
            "1" => "1 квартал",
            "2" => "2 квартал",
            "3" => "3 квартал",
            "4" => "4 квартал",
            _ => "Все кварталы"
        };
    }
}
