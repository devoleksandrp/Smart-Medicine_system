namespace SmartMedicine.Exceptions
{
    // Виняток: пацієнта не знайдено в системі
    public class PatientNotFoundException : MedicalException
    {
        public PatientNotFoundException(string fullName)
            : base("Пацієнта \"" + fullName + "\" не знайдено в системі")
        {
        }
    }
}
