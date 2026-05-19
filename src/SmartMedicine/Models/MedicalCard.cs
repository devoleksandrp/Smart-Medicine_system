using System.Collections.Generic;

namespace SmartMedicine.Models
{
    // Електронна карта хворого — містить історію хвороби
    public class MedicalCard
    {
        public Patient Owner { get; private set; }

        // Історія хвороби: перелік діагнозів
        public List<Diagnosis> History { get; private set; }

        // Призначення ліків
        public List<Prescription> Prescriptions { get; private set; }

        // Протоколи оглядів
        public List<ExaminationProtocol> Protocols { get; private set; }

        public MedicalCard(Patient owner)
        {
            Owner = owner;
            History = new List<Diagnosis>();
            Prescriptions = new List<Prescription>();
            Protocols = new List<ExaminationProtocol>();
        }

        // Додати діагноз до історії хвороби
        public void AddDiagnosis(Diagnosis diagnosis)
        {
            History.Add(diagnosis);
        }
    }
}
