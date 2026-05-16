using SmartMedicine.Enums;

namespace SmartMedicine.Models
{
    // Лікар — успадковує клас Person
    public class Doctor : Person
    {
        // Спеціалізація лікаря
        public DoctorSpecialty Specialty { get; set; }

        // Номер кабінету
        public int Office { get; set; }

        public Doctor(string fullName, int age, Gender gender, DoctorSpecialty specialty, int office)
            : base(fullName, age, gender)
        {
            Specialty = specialty;
            Office = office;
        }

        public override string GetRole()
        {
            return "Лікар";
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", спеціалізація: " + Specialty + ", кабінет " + Office;
        }
    }
}
