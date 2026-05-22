using System.Collections.Generic;
using SmartMedicine.Models;

namespace SmartMedicine.Interfaces
{
    // Інтерфейс аналітичної системи постановки діагнозу
    public interface IDiagnosable
    {
        // За переліком симптомів повертає ймовірний діагноз
        Diagnosis Analyze(List<Symptom> symptoms);
    }
}
