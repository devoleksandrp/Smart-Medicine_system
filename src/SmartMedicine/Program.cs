using System;
using System.Collections.Generic;
using System.IO;
using SmartMedicine.Models;
using SmartMedicine.Services;
using SmartMedicine.Events;
using SmartMedicine.Exceptions;
using SmartMedicine.Localization;
using SmartMedicine.Helpers;

namespace SmartMedicine
{
    // Точка входу в програму "Моделювання бізнес-процесів в системі Smart-медицина"
    class Program
    {
        private static LocalizationService _loc;
        private static SmartMedicineSystem _system;

        static void Main(string[] args)
        {
            // Виведення кирилиці в консоль
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Ініціалізація локалізації (мова за замовчуванням — українська)
            string locPath = Path.Combine(AppContext.BaseDirectory, "Resources", "localization.json");
            _loc = new LocalizationService(locPath, "uk");

            // Ініціалізація системи та демонстраційних даних
            _system = new SmartMedicineSystem();
            DataSeeder.Seed(_system);
            DebugLogger.Log("Систему ініціалізовано: пацієнтів=" + _system.Patients.Count);

            // Підписка на події системи
            _system.Scheduler.OnReminder += Scheduler_OnReminder;
            _system.Monitor.OnCriticalCondition += Monitor_OnCriticalCondition;

            Console.WriteLine("=== " + _loc.Get("app.title") + " ===");

            // Головний цикл меню
            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": ShowPatients(); break;
                        case "2": ScheduleAppointment(); break;
                        case "3": MakeDiagnosis(); break;
                        case "4": RecommendTreatment(); break;
                        case "5": ShowHistory(); break;
                        case "0": running = false; break;
                        default:
                            Console.WriteLine("Невірний пункт меню");
                            break;
                    }
                }
                catch (MedicalException ex)
                {
                    // Обробка винятків предметної області
                    Console.WriteLine("Помилка: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Непередбачена помилка: " + ex.Message);
                }

                Console.WriteLine();
            }

            Console.WriteLine(_loc.Get("menu.exit"));
        }

        // Обробник події нагадування про прийом
        private static void Scheduler_OnReminder(object sender, AppointmentEventArgs e)
        {
            Console.WriteLine(">> " + _loc.Get("reminder.text") + ": " + e.Appointment);
        }

        // Обробник події критичного стану пацієнта
        private static void Monitor_OnCriticalCondition(object sender, CriticalConditionEventArgs e)
        {
            Console.WriteLine(">> " + _loc.Get("critical.warning") + ": "
                + e.Patient.FullName + " — " + e.Reason);
        }

        // Виведення головного меню
        private static void ShowMenu()
        {
            Console.WriteLine(_loc.Get("menu.header") + ":");
            Console.WriteLine("1 — " + _loc.Get("menu.patients"));
            Console.WriteLine("2 — " + _loc.Get("menu.schedule"));
            Console.WriteLine("3 — " + _loc.Get("menu.diagnose"));
            Console.WriteLine("4 — " + _loc.Get("menu.recommend"));
            Console.WriteLine("5 — " + _loc.Get("menu.history"));
            Console.WriteLine("0 — " + _loc.Get("menu.exit"));
            Console.Write("> ");
        }

        // Пункт 1: список пацієнтів
        private static void ShowPatients()
        {
            foreach (Patient p in _system.Patients)
                Console.WriteLine(p.GetInfo());
        }

        // Пункт 2: записати пацієнта на прийом
        private static void ScheduleAppointment()
        {
            Patient patient = _system.Patients[0];
            Doctor doctor = _system.Doctors[0];
            DateTime when = DateTime.Now.AddDays(1);

            Appointment appointment = _system.Scheduler.Schedule(patient, doctor, when);
            Console.WriteLine("Створено запис: " + appointment);
        }

        // Пункт 3: поставити діагноз за симптомами
        private static void MakeDiagnosis()
        {
            Patient patient = _system.Patients[0];

            List<Symptom> symptoms = new List<Symptom>
            {
                new Symptom("Головний біль", 6),
                new Symptom("Висока температура", 9),
                new Symptom("Кашель", 5)
            };

            // Перевірка на критичний стан перед діагностикою
            _system.Monitor.Check(patient, symptoms);

            Diagnosis diagnosis = _system.Analyzer.Analyze(symptoms);
            patient.Card.AddDiagnosis(diagnosis);

            Console.WriteLine(_loc.Get("diagnosis.result") + ": " + diagnosis);
        }

        // Пункт 4: рекомендувати лікування за критерієм ціна-якість
        private static void RecommendTreatment()
        {
            List<Medication> best = _system.Recommender.Recommend("Грип");
            Console.WriteLine(_loc.Get("treatment.best") + ":");
            foreach (Medication m in best)
                Console.WriteLine("  " + m + " (ціна/якість " + m.PriceQualityRatio.ToString("F1") + ")");
        }

        // Пункт 5: показати історію хвороби та зберегти у файл
        private static void ShowHistory()
        {
            Patient patient = _system.Patients[0];

            if (patient.Card.History.Count == 0)
            {
                Console.WriteLine("Історія хвороби порожня. Спочатку поставте діагноз (пункт 3).");
                return;
            }

            foreach (Diagnosis d in patient.Card.History)
                Console.WriteLine(d);

            // Збереження історії у файл
            string file = Path.Combine(AppContext.BaseDirectory, "history.txt");
            MedicalCardStorage storage = new MedicalCardStorage(file);
            storage.SaveHistory(patient);
            Console.WriteLine("Історію збережено у файл: " + file);
        }
    }
}
