
using System;

namespace YMH219_KeyEventLogger.Models
{
    public class KeyLog
    {
        public string KeyName { get; set; }

        public DateTime PressedAt { get; set; }

        public KeyLog(string keyName)
        {
            KeyName = keyName;
            PressedAt = DateTime.Now;
        }
    }
}
