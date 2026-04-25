using System;
using System.IO;

namespace ApiRatesWinForms
{
    public static class Logger
    {
        private static readonly string logFile = "log.txt";

        public static void Log(string message)
        {
            string line = $"{DateTime.Now:HH:mm:ss} | {message}";

            // Запис у файл
            File.AppendAllText(logFile, line + Environment.NewLine);

            // Подія для UI
            OnLog?.Invoke(line);
        }

        // Подія для підписки з UI
        public static event Action<string>? OnLog;
    }
}