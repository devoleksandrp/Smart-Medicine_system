using System;

namespace SmartMedicine.Models
{
    // Діагноз пацієнта
    public class Diagnosis
    {
        public string DiseaseName { get; set; }
        public double Confidence { get; set; }   // впевненість системи (0..1)
        public DateTime Date { get; set; }

        public Diagnosis(string diseaseName, double confidence)
        {
            DiseaseName = diseaseName;
            Confidence = confidence;
            Date = DateTime.Now;
        }

        public override string ToString()
        {
            return DiseaseName + " (впевненість " + Confidence.ToString("P0") + ") від " + Date.ToString("dd.MM.yyyy");
        }
    }
}
