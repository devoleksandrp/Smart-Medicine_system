using System;

namespace SmartMedicine.Helpers
{
    // Тимчасовий логер для відлагодження (буде видалено перед здачею)
    public static class DebugLogger
    {
        public static void Log(string message)
        {
            Console.WriteLine("[DEBUG] " + message);
        }
    }
}
