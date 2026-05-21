namespace SmartMedicine.Exceptions
{
    // Виняток: некоректний запис на прийом
    public class InvalidAppointmentException : MedicalException
    {
        public InvalidAppointmentException(string message) : base(message)
        {
        }
    }
}
