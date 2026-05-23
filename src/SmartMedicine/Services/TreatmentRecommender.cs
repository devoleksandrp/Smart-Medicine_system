using System.Collections.Generic;
using SmartMedicine.Interfaces;
using SmartMedicine.Models;

namespace SmartMedicine.Services
{
    // Рекомендаційна система: підбирає ліки за критерієм ціна-якість
    public class TreatmentRecommender : IRecommendable
    {
        // Каталог варіантів ліків за назвами хвороб
        private readonly Dictionary<string, List<Medication>> _catalog;

        public TreatmentRecommender()
        {
            _catalog = new Dictionary<string, List<Medication>>();
        }

        // Додати варіанти ліків для хвороби
        public void AddOptions(string diseaseName, List<Medication> medications)
        {
            _catalog[diseaseName] = medications;
        }

        // Повертає ліки, відсортовані за оптимальним співвідношенням ціна-якість
        public List<Medication> Recommend(string diseaseName)
        {
            if (!_catalog.ContainsKey(diseaseName))
                return new List<Medication>();

            List<Medication> options = new List<Medication>(_catalog[diseaseName]);
            options.Sort();  // використовує IComparable (ціна-якість)
            return options;
        }
    }
}
