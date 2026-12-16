namespace Kursach.Core
{
    public class RealEstateObject {
        public int id {get; set;} = 0;
        public string location {get; set;}
        public string location_type {get; set;}
        public int year {get; set;}
        public string quarter {get; set;}
        public string indicator {get; set;}
        public decimal price_unit {get; set;}
    }
}