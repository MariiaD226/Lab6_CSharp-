using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using StudentRegistry.Models;

namespace StudentRegistry.Services
{
    public class JsonStorageService
    {
        private readonly string _filePath = "students.json";

        private readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true
        };

        public void Save(IEnumerable<Student> students)
        {
            string json = JsonSerializer.Serialize(students, _options);
            File.WriteAllText(_filePath, json);
        }

        public List<Student> Load()
        {
            if (!File.Exists(_filePath))
                return new List<Student>();

            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Student>();

            return JsonSerializer.Deserialize<List<Student>>(
                json, _options) ?? new List<Student>();
        }
    }
}