using System.Collections.Generic;
using SmartMedicine.Enums;

namespace SmartMedicine.Models
{
    // Хвороба — назва та перелік характерних симптомів
    public class Disease
    {
        public string Name { get; set; }

        // Типові симптоми хвороби
        public List<string> TypicalSymptoms { get; set; }

        // Рекомендований профіль лікаря
        public DoctorSpecialty RecommendedSpecialty { get; set; }

        public Disease(string name, DoctorSpecialty recommendedSpecialty)
        {
            Name = name;
            RecommendedSpecialty = recommendedSpecialty;
            TypicalSymptoms = new List<string>();
        }
    }
}
