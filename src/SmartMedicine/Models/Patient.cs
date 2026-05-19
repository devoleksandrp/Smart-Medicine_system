using SmartMedicine.Enums;

namespace SmartMedicine.Models
{
    // Пацієнт — успадковує клас Person
    public class Patient : Person
    {
        // Лічильник для автоматичної генерації номера картки
        private static int _counter = 1000;

        public int Id { get; private set; }

        // Електронна карта хворого (композиція)
        public MedicalCard Card { get; private set; }

        public Patient(string fullName, int age, Gender gender)
            : base(fullName, age, gender)
        {
            Id = ++_counter;
            Card = new MedicalCard(this);
        }

        public override string GetRole()
        {
            return "Пацієнт";
        }

        public override string GetInfo()
        {
            return base.GetInfo() + " (картка №" + Id + ")";
        }
    }
}
