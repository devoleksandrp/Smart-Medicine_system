using System;

namespace SmartMedicine.Exceptions
{
    // Базовий клас винятків предметної області Smart-медицина
    public class MedicalException : Exception
    {
        public MedicalException(string message) : base(message)
        {
        }
    }
}
