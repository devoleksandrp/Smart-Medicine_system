namespace SmartMedicine.Models
{
    // Симптом хвороби
    public class Symptom
    {
        public string Name { get; set; }
        public int Severity { get; set; }  // тяжкість від 1 до 10

        public Symptom(string name, int severity)
        {
            Name = name;
            Severity = severity;
        }

        public override string ToString()
        {
            return Name + " (тяжкість " + Severity + ")";
        }
    }
}
