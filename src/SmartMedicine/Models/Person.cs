using System;
using SmartMedicine.Enums;

namespace SmartMedicine.Models
{
    // Абстрактний базовий клас для людини (пацієнт або лікар)
    public abstract class Person
    {
        // Закриті поля класу
        private string _fullName;
        private int _age;

        public Person(string fullName, int age, Gender gender)
        {
            FullName = fullName;
            Age = age;
            Gender = gender;
        }

        // Відкрита властивість з перевіркою імені
        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім");
                _fullName = value;
            }
        }

        // Відкрита властивість з перевіркою віку
        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0 || value > 150)
                    throw new ArgumentOutOfRangeException(nameof(value), "Некоректний вік");
                _age = value;
            }
        }

        public Gender Gender { get; set; }

        // Абстрактний метод — кожен похідний клас описує свою роль
        public abstract string GetRole();

        // Віртуальний метод виведення інформації (поліморфізм)
        public virtual string GetInfo()
        {
            return GetRole() + ": " + FullName + ", вік " + Age;
        }
    }
}
