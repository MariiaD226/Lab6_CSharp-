using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Models
{
    public class LogEntry
    {
        public DateTime Time { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}