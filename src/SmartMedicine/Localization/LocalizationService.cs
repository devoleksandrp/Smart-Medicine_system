using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace SmartMedicine.Localization
{
    // Сервіс локалізації — читає рядки інтерфейсу з JSON-файлу
    public class LocalizationService
    {
        // Словник: ключ -> (мова -> переклад)
        private Dictionary<string, Dictionary<string, string>> _data;
        private string _language;

        public LocalizationService(string resourcePath, string language)
        {
            _language = language;
            Load(resourcePath);
        }

        // Поточна мова інтерфейсу
        public string Language
        {
            get { return _language; }
            set { _language = value; }
        }

        // Завантаження словника локалізації з файлу
        private void Load(string resourcePath)
        {
            if (!File.Exists(resourcePath))
                throw new FileNotFoundException("Файл локалізації не знайдено", resourcePath);

            string json = File.ReadAllText(resourcePath);
            _data = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(json);
        }

        // Отримати рядок за ключем для поточної мови
        public string Get(string key)
        {
            if (_data != null
                && _data.ContainsKey(key)
                && _data[key].ContainsKey(_language))
            {
                return _data[key][_language];
            }
            // Якщо переклад відсутній — повертаємо сам ключ
            return key;
        }
    }
}
