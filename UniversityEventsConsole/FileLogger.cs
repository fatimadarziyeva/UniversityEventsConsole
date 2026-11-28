using System;
using System.IO;

namespace UniversityEventsConsole
{
    public static class FileLogger
    {
        private static readonly string LogFilePath = "events-log.txt";

        public static void Log(string operation, string result)
        {
            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operation} | {result}";
            File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
        }
    }
}