using System;
using SmartMedicine.Models;

namespace SmartMedicine.Events
{
    // Делегат-обробник нагадування про візит до лікаря
    public delegate void AppointmentReminderHandler(object sender, AppointmentEventArgs e);

    // Делегат-обробник критичного стану пацієнта
    public delegate void CriticalConditionHandler(object sender, CriticalConditionEventArgs e);

    // Аргументи події нагадування про прийом
    public class AppointmentEventArgs : EventArgs
    {
        public Appointment Appointment { get; private set; }

        public AppointmentEventArgs(Appointment appointment)
        {
            Appointment = appointment;
        }
    }

    // Аргументи події критичного стану пацієнта
    public class CriticalConditionEventArgs : EventArgs
    {
        public Patient Patient { get; private set; }
        public string Reason { get; private set; }

        public CriticalConditionEventArgs(Patient patient, string reason)
        {
            Patient = patient;
            Reason = reason;
        }
    }
}
