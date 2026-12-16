using DotNetEnv;

namespace Kursach.Core;

public class CalculationAggregatedIndicators {
    public decimal AvagePrice(List<RealEstateObject> lst) {
        decimal count = 0;
        foreach (var o in lst) {
            count += o.price_unit;
        }
        return count / lst.Count;
    }
}