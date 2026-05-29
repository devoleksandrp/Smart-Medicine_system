using System.Collections.Generic;
using SmartMedicine.Interfaces;
using SmartMedicine.Models;
using SmartMedicine.Exceptions;

namespace SmartMedicine.Services
{
    // Аналітична система уточнення та постановки діагнозу
    public class DiagnosisAnalyzer : IDiagnosable
    {
        private readonly List<Disease> _knownDiseases;

        public DiagnosisAnalyzer(List<Disease> knownDiseases)
        {
            _knownDiseases = knownDiseases;
        }

        // Аналізує симптоми та повертає найімовірніший діагноз
        public Diagnosis Analyze(List<Symptom> symptoms)
        {
            if (symptoms == null || symptoms.Count == 0)
                throw new DiagnosisException("Неможливо поставити діагноз без симптомів");

            Disease best = null;
            double bestScore = 0;

            foreach (Disease disease in _knownDiseases)
            {
                // Пропускаємо хвороби без описаних симптомів
                if (disease.TypicalSymptoms.Count == 0)
                    continue;

                int matches = 0;
                foreach (Symptom symptom in symptoms)
                {
                    if (disease.TypicalSymptoms.Contains(symptom.Name))
                        matches++;
                }

                // Частка співпадінь симптомів
                double score = (double)matches / disease.TypicalSymptoms.Count;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = disease;
                }
            }

            if (best == null)
                throw new DiagnosisException("Не вдалося співставити симптоми з відомими хворобами");

            return new Diagnosis(best.Name, bestScore);
        }
    }
}
