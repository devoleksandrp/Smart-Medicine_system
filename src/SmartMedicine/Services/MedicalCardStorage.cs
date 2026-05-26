using System.IO;
using SmartMedicine.Models;

namespace SmartMedicine.Services
{
    // Збереження та читання історії хвороби у файл (доступ до історії пацієнта)
    public class MedicalCardStorage
    {
        private readonly string _filePath;

        public MedicalCardStorage(string filePath)
        {
            _filePath = filePath;
        }

        // Зберегти історію хвороби пацієнта у текстовий файл
        public void SaveHistory(Patient patient)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false))
            {
                writer.WriteLine("Історія хвороби пацієнта: " + patient.FullName + " (картка №" + patient.Id + ")");
                writer.WriteLine(new string('-', 40));
                foreach (Diagnosis d in patient.Card.History)
                    writer.WriteLine(d.ToString());
            }
        }

        // Прочитати збережену історію з файлу
        public string ReadHistory()
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException("Файл історії хвороби не знайдено", _filePath);

            return File.ReadAllText(_filePath);
        }
    }
}
