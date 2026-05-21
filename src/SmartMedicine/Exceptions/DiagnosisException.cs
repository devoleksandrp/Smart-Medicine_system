namespace SmartMedicine.Exceptions
{
    // Виняток: неможливо поставити діагноз
    public class DiagnosisException : MedicalException
    {
        public DiagnosisException(string message) : base(message)
        {
        }
    }
}
