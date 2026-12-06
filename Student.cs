using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace StudentRegistry.Models
{
    public class Student : INotifyPropertyChanged
    {
        private int _id;
        private string _name = string.Empty;
        private int _age;
        private double _mass;
        private List<double> _marks = new();

        public int Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged();
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                _age = value;
                OnPropertyChanged();
            }
        }

        public double Mass
        {
            get => _mass;
            set
            {
                _mass = value;
                OnPropertyChanged();
            }
        }

        public List<double> Marks
        {
            get => _marks;
            set
            {
                List<double> newMarks = value ?? new List<double>();

                if (_marks.SequenceEqual(newMarks))
                    return;

                double previousAverage = AverageMark;
                bool hadPreviousMarks = _marks.Count > 0;

                _marks = newMarks;

                OnPropertyChanged();
                OnPropertyChanged(nameof(AverageMark));
                OnPropertyChanged(nameof(MarksText));

                if (hadPreviousMarks)
                {
                    OnMarksChanged(new MarksChangedEventArgs(
                        Id,
                        previousAverage,
                        AverageMark,
                        true));
                }
            }
        }

        [JsonIgnore]
        public string MarksText
        {
            get => string.Join("; ", Marks);

            set
            {
                List<double> parsedMarks = new();

                foreach (string item in value.Split(';'))
                {
                    if (double.TryParse(
                        item.Trim(),
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out double mark))
                    {
                        parsedMarks.Add(mark);
                    }
                }

                Marks = parsedMarks;
            }
        }

        [JsonIgnore]
        public double AverageMark =>
            Marks.Count > 0 ? Marks.Average() : 0;

        public event PropertyChangedEventHandler? PropertyChanged;

        public event EventHandler<MarksChangedEventArgs>? MarksChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        protected virtual void OnMarksChanged(
            MarksChangedEventArgs eventArgs)
        {
            MarksChanged?.Invoke(this, eventArgs);
        }
    }
}