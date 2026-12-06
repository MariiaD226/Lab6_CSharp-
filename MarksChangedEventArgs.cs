using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Models
{
    public class MarksChangedEventArgs : EventArgs
    {
        public int StudentId { get; }
        public double PreviousAverage { get; }
        public double NewAverage { get; }
        public DateTime ChangedAt { get; }
        public bool HadPreviousMarks { get; }

        public MarksChangedEventArgs(
            int studentId,
            double previousAverage,
            double newAverage,
            bool hadPreviousMarks)
        {
            StudentId = studentId;
            PreviousAverage = previousAverage;
            NewAverage = newAverage;
            HadPreviousMarks = hadPreviousMarks;
            ChangedAt = DateTime.Now;
        }

    }
}
