using System;
using System.Collections.Generic;
using SmartMedicine.Models;
using SmartMedicine.Events;
using SmartMedicine.Exceptions;

namespace SmartMedicine.Services
{
    // Електронний запис на прийом
    public class AppointmentScheduler
    {
        private readonly List<Appointment> _appointments;

        // Подія нагадування про візит до лікаря
        public event AppointmentReminderHandler OnReminder;

        public AppointmentScheduler()
        {
            _appointments = new List<Appointment>();
        }

        public IReadOnlyList<Appointment> Appointments
        {
            get { return _appointments; }
        }

        // Записати пацієнта на прийом
        public Appointment Schedule(Patient patient, Doctor doctor, DateTime date)
        {
            if (patient == null)
                throw new InvalidAppointmentException("Не вказано пацієнта");
            if (doctor == null)
                throw new InvalidAppointmentException("Не вказано лікаря");
            if (date < DateTime.Now)
                throw new InvalidAppointmentException("Неможливо записатися на минулу дату");

            Appointment appointment = new Appointment(patient, doctor, date);
            _appointments.Add(appointment);

            // Автоматичне нагадування про візит
            if (OnReminder != null)
                OnReminder(this, new AppointmentEventArgs(appointment));

            return appointment;
        }
    }
}
