using System.Collections.Generic;
using SmartMedicine.Models;
using SmartMedicine.Enums;

namespace SmartMedicine.Services
{
    // Заповнення системи демонстраційними даними
    public static class DataSeeder
    {
        public static void Seed(SmartMedicineSystem system)
        {
            // Лікарі
            system.Doctors.Add(new Doctor("Іваненко Олег Петрович", 45, Gender.Male, DoctorSpecialty.Therapist, 101));
            system.Doctors.Add(new Doctor("Коваленко Марія Іванівна", 38, Gender.Female, DoctorSpecialty.Cardiologist, 205));
            system.Doctors.Add(new Doctor("Шевченко Андрій Васильович", 52, Gender.Male, DoctorSpecialty.Neurologist, 310));

            // Пацієнти
            system.Patients.Add(new Patient("Петренко Іван Сергійович", 30, Gender.Male));
            system.Patients.Add(new Patient("Сидоренко Олена Миколаївна", 27, Gender.Female));

            // Довідник хвороб з типовими симптомами
            Disease flu = new Disease("Грип", DoctorSpecialty.Therapist);
            flu.TypicalSymptoms.AddRange(new[] { "Висока температура", "Кашель", "Головний біль" });

            Disease hypertension = new Disease("Гіпертонія", DoctorSpecialty.Cardiologist);
            hypertension.TypicalSymptoms.AddRange(new[] { "Високий тиск", "Головний біль", "Запаморочення" });

            Disease migraine = new Disease("Мігрень", DoctorSpecialty.Neurologist);
            migraine.TypicalSymptoms.AddRange(new[] { "Головний біль", "Світлобоязнь", "Нудота" });

            system.Diseases.Add(flu);
            system.Diseases.Add(hypertension);
            system.Diseases.Add(migraine);
            system.InitAnalyzer();

            // Каталог ліків (варіанти за критерієм ціна-якість)
            system.Recommender.AddOptions("Грип", new List<Medication>
            {
                new Medication("Парацетамол", 35m, 6),
                new Medication("Терафлю", 120m, 7),
                new Medication("Аміксин", 250m, 9)
            });
            system.Recommender.AddOptions("Гіпертонія", new List<Medication>
            {
                new Medication("Еналаприл", 45m, 7),
                new Medication("Лозартан", 160m, 9)
            });
            system.Recommender.AddOptions("Мігрень", new List<Medication>
            {
                new Medication("Ібупрофен", 50m, 6),
                new Medication("Суматриптан", 220m, 9)
            });
        }
    }
}
