
using System;
using System.Collections.Generic;
using System.IO;
using YMH219_KeyEventLogger.Models;

namespace YMH219_KeyEventLogger.Services
{
    public class KeyLoggerService
    {
        private List<KeyLog> logs = new List<KeyLog>();

        public bool IsLogging { get; private set; }

        public List<KeyLog> Logs
        {
            get { return logs; }
        }

        public void StartLogging()
        {
            IsLogging = true;
        }

        public void StopLogging()
        {
            IsLogging = false;
        }

        public void AddLog(string keyName)
        {
            if (!IsLogging)
                return;

            KeyLog log = new KeyLog(keyName);
            logs.Add(log);
        }

        public void ClearLogs()
        {
            logs.Clear();
        }

        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (KeyLog log in logs)
                {
                    writer.WriteLine(
                        $"{log.KeyName} - {log.PressedAt:yyyy-MM-dd HH:mm:ss}"
                    );
                }
            }
        }
    }
}
