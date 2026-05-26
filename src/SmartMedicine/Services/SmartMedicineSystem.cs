using System.Collections.Generic;
using SmartMedicine.Models;
using SmartMedicine.Enums;
using SmartMedicine.Exceptions;

namespace SmartMedicine.Services
{
    // Головний клас системи Smart-медицина — об'єднує дані та сервіси
    public class SmartMedicineSystem
    {
        // Дані системи
        public List<Patient> Patients { get; private set; }
        public List<Doctor> Doctors { get; private set; }
        public List<Disease> Diseases { get; private set; }

        // Сервіси системи
        public AppointmentScheduler Scheduler { get; private set; }
        public DiagnosisAnalyzer Analyzer { get; private set; }
        public TreatmentRecommender Recommender { get; private set; }
        public PatientMonitor Monitor { get; private set; }

        public SmartMedicineSystem()
        {
            Patients = new List<Patient>();
            Doctors = new List<Doctor>();
            Diseases = new List<Disease>();

            Scheduler = new AppointmentScheduler();
            Recommender = new TreatmentRecommender();
            Monitor = new PatientMonitor();
            // Analyzer створюється після заповнення довідника хвороб
        }

        // Знайти пацієнта за ім'ям
        public Patient FindPatient(string fullName)
        {
            foreach (Patient p in Patients)
            {
                if (p.FullName == fullName)
                    return p;
            }
            throw new PatientNotFoundException(fullName);
        }

        // Знайти лікаря за профілем хвороби
        public Doctor FindDoctorBySpecialty(DoctorSpecialty specialty)
        {
            foreach (Doctor d in Doctors)
            {
                if (d.Specialty == specialty)
                    return d;
            }
            return null;
        }

        // Ініціалізувати аналізатор діагнозів після заповнення довідника
        public void InitAnalyzer()
        {
            Analyzer = new DiagnosisAnalyzer(Diseases);
        }
    }
}
