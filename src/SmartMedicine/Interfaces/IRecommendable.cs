using System.Collections.Generic;
using SmartMedicine.Models;

namespace SmartMedicine.Interfaces
{
    // Інтерфейс рекомендаційної системи лікування
    public interface IRecommendable
    {
        // Підібрати оптимальні ліки за критерієм ціна-якість
        List<Medication> Recommend(string diseaseName);
    }
}
