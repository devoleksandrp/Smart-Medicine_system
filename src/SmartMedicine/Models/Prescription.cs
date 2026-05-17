using System;
using System.Collections.Generic;

namespace SmartMedicine.Models
{
    // Призначення ліків пацієнту
    public class Prescription
    {
        public Doctor Doctor { get; set; }
        public List<Medication> Medications { get; set; }
        public DateTime Date { get; set; }

        public Prescription(Doctor doctor)
        {
            Doctor = doctor;
            Medications = new List<Medication>();
            Date = DateTime.Now;
        }

        // Загальна вартість призначення
        public decimal TotalCost()
        {
            decimal sum = 0;
            foreach (Medication m in Medications)
                sum += m.Price;
            return sum;
        }
    }
}
