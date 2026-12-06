using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentRegistry.Models;
using System.Collections.ObjectModel;

namespace StudentRegistry.Services
{
    public class DeanOfficeNotifier
    {
        public ObservableCollection<string> Notifications { get; } = new();

        public void OnMarksChanged(
            object? sender,
            MarksChangedEventArgs e)
        {
            if (!e.HadPreviousMarks)
                return;

            if (e.NewAverage < 3)
            {
                Notifications.Add(
                    $"Увага! Студент ID {e.StudentId} " +
                    $"має середній бал {e.NewAverage:F2}.");
            }
        }
    }
}
