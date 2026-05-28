using System;

namespace SmartMedicine.Models
{
    // Ліки — реалізує IComparable для порівняння за критерієм ціна-якість
    public class Medication : IComparable<Medication>
    {
        public string Name { get; set; }
        public decimal Price { get; set; }   // ціна, грн
        public int Quality { get; set; }     // якість від 1 до 10

        public Medication(string name, decimal price, int quality)
        {
            Name = name;
            Price = price;
            Quality = quality;
        }

        // Співвідношення ціна-якість: чим менше, тим вигідніше
        public decimal PriceQualityRatio
        {
            get { return Price / Quality; }
        }

        // Порівняння за співвідношенням ціна-якість
        public int CompareTo(Medication other)
        {
            if (other == null) return 1;
            return PriceQualityRatio.CompareTo(other.PriceQualityRatio);
        }

        public override string ToString()
        {
            return Name + ": " + Price + " грн, якість " + Quality + "/10";
        }
    }
}
