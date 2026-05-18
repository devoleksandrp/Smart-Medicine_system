using System;
using System.Collections.Generic;

namespace SmartMedicine.Models
{
    // Електронний протокол огляду хворого
    public class ExaminationProtocol
    {
        public Doctor Doctor { get; set; }
        public Patient Patient { get; set; }
        public List<Symptom> Symptoms { get; set; }
        public Diagnosis Diagnosis { get; set; }
        public string Recommendations { get; set; }
        public DateTime Date { get; set; }

        public ExaminationProtocol(Doctor doctor, Patient patient)
        {
            Doctor = doctor;
            Patient = patient;
            Symptoms = new List<Symptom>();
            Date = DateTime.Now;
        }
    }
}
