using System;
using System.IO;

namespace UniversityEventsConsole
{
    public static class FileLogger
    {
        private static readonly string LogFilePath = "events-log.txt";

        public static void Log(string operation, string result, string? errorMessage = null)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            string logLine = string.IsNullOrEmpty(errorMessage)
                ? $"{timestamp} | {operation} | {result}"
                : $"{timestamp} | {operation} | {result}: {errorMessage}";

            File.AppendAllText(LogFilePath, logLine + Environment.NewLine);
        }
    }
}