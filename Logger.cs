using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentRegistry.Models;
using System.Collections.ObjectModel;

namespace StudentRegistry.Services
{
    public class Logger
    {
        public ObservableCollection<LogEntry> Logs { get; } = new();

        public void OnMarksChanged(
            object? sender,
            MarksChangedEventArgs e)
        {
            Logs.Add(new LogEntry
            {
                Time = e.ChangedAt,
                Message = $"Студент ID {e.StudentId}: " +
                          $"середній бал змінено з " +
                          $"{e.PreviousAverage:F2} на {e.NewAverage:F2}"
            });
        }
    }
}
