using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using StudentRegistry.Commands;
using StudentRegistry.Models;
using StudentRegistry.Services;

namespace StudentRegistry.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly StudentGroup _group = new("Група 1");
        private readonly JsonStorageService _storage = new();

        private Student? _selectedStudent;
        private string _searchText = string.Empty;
        private double _minimumAverageMark;
        private string _status = "Готово";
        private bool _loggerEnabled = true;

        private readonly Logger _logger = new();
        private readonly DeanOfficeNotifier _deanNotifier = new();

        public ObservableCollection<LogEntry> Logs => _logger.Logs;

        public ObservableCollection<string> Notifications =>
            _deanNotifier.Notifications;

        public ObservableCollection<Student> Students => _group.Students;

        public ICollectionView StudentsView { get; }

        public Student? SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                _selectedStudent = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                StudentsView.Refresh();
            }
        }

        public double MinimumAverageMark
        {
            get => _minimumAverageMark;
            set
            {
                _minimumAverageMark = value;
                OnPropertyChanged();
                StudentsView.Refresh();
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
            }
        }

        public bool LoggerEnabled
        {
            get => _loggerEnabled;
            set
            {
                if (_loggerEnabled == value)
                    return;

                _loggerEnabled = value;

                foreach (Student student in Students)
                {
                    if (value)
                        student.MarksChanged += _logger.OnMarksChanged;
                    else
                        student.MarksChanged -= _logger.OnMarksChanged;
                }

                OnPropertyChanged();
            }
        }

        public Dictionary<string, Comparison<Student>> SortOptions { get; }
            = new()
            {
                ["name"] = (a, b) =>
                    string.Compare(a.Name, b.Name,
                        StringComparison.OrdinalIgnoreCase),

                ["age"] = (a, b) => a.Age.CompareTo(b.Age),

                ["mass"] = (a, b) => a.Mass.CompareTo(b.Mass),

                ["mark"] = (a, b) =>
                    a.AverageMark.CompareTo(b.AverageMark)
            };

        public RelayCommand AddCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand RemoveCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand LoadCommand { get; }
        public RelayCommand SortCommand { get; }

        public MainViewModel()
        {
            StudentsView = CollectionViewSource.GetDefaultView(Students);
            StudentsView.Filter = FilterStudent;

            foreach (Student student in Students)
            {
                SubscribeToStudent(student);
            }

            AddCommand = new RelayCommand(_ => AddStudent());

            UpdateCommand = new RelayCommand(
                _ => UpdateStudent(),
                _ => SelectedStudent != null);

            RemoveCommand = new RelayCommand(
                _ => RemoveStudent(),
                _ => SelectedStudent != null);

            SaveCommand = new RelayCommand(_ => SaveStudents());
            LoadCommand = new RelayCommand(_ => LoadStudents());

            SortCommand = new RelayCommand(
                parameter => SortStudents(
                    parameter?.ToString() ?? "name"));

            AddSampleStudents();
        }

        private bool FilterStudent(object item)
        {
            if (item is not Student student)
                return false;

            bool matchesName =
                string.IsNullOrWhiteSpace(SearchText) ||
                student.Name.Contains(
                    SearchText,
                    StringComparison.OrdinalIgnoreCase);

            bool matchesMark =
                student.AverageMark >= MinimumAverageMark;

            return matchesName && matchesMark;
        }

        private void AddStudent()
        {
            int newId = Students.Count == 0
                ? 1
                : Students.Max(s => s.Id) + 1;

            Student student = new()
            {
                Id = newId,
                Name = "Новий студент",
                Age = 18,
                Mass = 60,
                Marks = new List<double> { 10, 11, 12 }
            };

            if (_group.Add(student))
            {
                SubscribeToStudent(student);

                SelectedStudent = student;
                Status = "Студента додано";
            }
        }

        private void UpdateStudent()
        {
            if (SelectedStudent == null)
                return;

            if (_group.Update(SelectedStudent))
            {
                StudentsView.Refresh();
                Status = "Дані оновлено";
            }
        }

        private void RemoveStudent()
        {
            if (SelectedStudent == null)
                return;

            int id = SelectedStudent.Id;

            Student studentToRemove = SelectedStudent;

            if (_group.Remove(id))
            {
                UnsubscribeFromStudent(studentToRemove);

                SelectedStudent = null;
                Status = "Студента видалено";
            }
        }

        private void SortStudents(string key)
        {
            key = key.ToLowerInvariant();

            if (!SortOptions.TryGetValue(
                key, out Comparison<Student>? comparison))
            {
                Status = "Невідомий критерій сортування";
                return;
            }

            List<Student> sorted = Students
                .OrderBy(s => s, Comparer<Student>.Create(comparison))
                .ToList();

            for (int i = 0; i < sorted.Count; i++)
                Students.Move(Students.IndexOf(sorted[i]), i);

            StudentsView.Refresh();
            Status = $"Сортування: {key}";
        }

        private void SaveStudents()
        {
            try
            {
                _storage.Save(Students);
                Status = "Дані збережено у students.json";
            }
            catch (Exception ex)
            {
                Status = $"Помилка збереження: {ex.Message}";
            }
        }

        private void LoadStudents()
        {
            try
            {
                List<Student> loaded = _storage.Load();

                foreach (Student student in Students.ToList())
                {
                    UnsubscribeFromStudent(student);
                }

                _group.Clear();

                foreach (Student student in loaded)
                    _group.Add(student);

                foreach (Student student in Students)
                {
                    SubscribeToStudent(student);
                }

                SelectedStudent = null;
                StudentsView.Refresh();

                Status = $"Завантажено записів: {Students.Count}";
            }
            catch (Exception ex)
            {
                Status = $"Помилка завантаження: {ex.Message}";
            }
        }

        private void AddSampleStudents()
        {
            _group.Add(new Student
            {
                Id = 1,
                Name = "Анна",
                Age = 19,
                Mass = 55,
                Marks = new List<double> { 10, 11, 12 }
            });

            _group.Add(new Student
            {
                Id = 2,
                Name = "Олександр",
                Age = 20,
                Mass = 72,
                Marks = new List<double> { 8, 9, 10 }
            });

            _group.Add(new Student
            {
                Id = 3,
                Name = "Марія",
                Age = 18,
                Mass = 60,
                Marks = new List<double> { 11, 12, 12 }
            });

            foreach (Student student in Students)
            {
                SubscribeToStudent(student);
            }
        }

        private void SubscribeToStudent(Student student)
        {
            student.MarksChanged += _logger.OnMarksChanged;
            student.MarksChanged += _deanNotifier.OnMarksChanged;
        }

        private void UnsubscribeFromStudent(Student student)
        {
            student.MarksChanged -= _logger.OnMarksChanged;
            student.MarksChanged -= _deanNotifier.OnMarksChanged;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}