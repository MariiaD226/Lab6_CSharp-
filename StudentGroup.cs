using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using StudentRegistry.Repositories;

namespace StudentRegistry.Models
{
    public class StudentGroup
    {
        private readonly Repository<Student> _repository = new();

        public string GroupName { get; set; }

        public ObservableCollection<Student> Students { get; }
            = new();

        public StudentGroup(string groupName)
        {
            GroupName = groupName;
        }

        public bool Add(Student student)
        {
            if (_repository.Find(s => s.Id == student.Id) != null)
                return false;

            _repository.Add(student);
            Students.Add(student);

            return true;
        }

        public bool Update(Student updatedStudent)
        {
            Student? existing = _repository.Find(
                s => s.Id == updatedStudent.Id);

            if (existing == null)
                return false;

            existing.Name = updatedStudent.Name;
            existing.Age = updatedStudent.Age;
            existing.Mass = updatedStudent.Mass;
            existing.Marks = updatedStudent.Marks.ToList();

            return true;
        }

        public bool Remove(int id)
        {
            bool removed = _repository.Remove(s => s.Id == id);

            if (!removed)
                return false;

            Student? student = Students.FirstOrDefault(
                s => s.Id == id);

            if (student != null)
                Students.Remove(student);

            return true;
        }

        public void Clear()
        {
            _repository.Clear();
            Students.Clear();
        }
    }
}