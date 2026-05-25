using System.Collections.Generic;
using SmartMedicine.Models;
using SmartMedicine.Events;

namespace SmartMedicine.Services
{
    // Моніторинг стану пацієнта — сигналізує про критичні ситуації
    public class PatientMonitor
    {
        // Поріг тяжкості симптому, що вважається критичним
        private const int CriticalThreshold = 9;

        // Подія критичного стану пацієнта
        public event CriticalConditionHandler OnCriticalCondition;

        // Перевірити симптоми пацієнта на критичність
        public void Check(Patient patient, List<Symptom> symptoms)
        {
            foreach (Symptom symptom in symptoms)
            {
                if (symptom.Severity >= CriticalThreshold)
                {
                    if (OnCriticalCondition != null)
                        OnCriticalCondition(this, new CriticalConditionEventArgs(patient, symptom.Name));
                }
            }
        }
    }
}
