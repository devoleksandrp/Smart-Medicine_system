using System;
using SmartMedicine.Enums;

namespace SmartMedicine.Models
{
    // Запис на прийом до лікаря
    public class Appointment
    {
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public DateTime Date { get; set; }
        public AppointmentStatus Status { get; set; }

        public Appointment(Patient patient, Doctor doctor, DateTime date)
        {
            Patient = patient;
            Doctor = doctor;
            Date = date;
            Status = AppointmentStatus.Scheduled;
        }

        public override string ToString()
        {
            return Date.ToString("dd.MM.yyyy HH:mm") + " — " + Doctor.FullName
                + " (" + Doctor.Specialty + "), пацієнт " + Patient.FullName + " [" + Status + "]";
        }
    }
}
