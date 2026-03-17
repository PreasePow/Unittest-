using System;

using System.Collections.Generic;

using System.Linq;



namespace StudentProject

{

    public class Student

    {

        public string? Id { get; set; }

        public string? Name { get; set; }

    }



    public class StudentManager

    {

        private readonly List<Student> _students = new();



        public bool AddStudent(Student? s)

        {

            if (s == null || string.IsNullOrEmpty(s.Id)) return false;

            if (_students.Any(x => x.Id == s.Id)) return false;

            _students.Add(s);

            return true;

        }



        public bool RemoveStudent(string id)

        {

            var student = _students.Find(x => x.Id == id);

            if (student == null) return false;

            return _students.Remove(student);

        }



        public int GetStudentCount() => _students.Count;



        public Student? GetById(string id) => _students.FirstOrDefault(x => x.Id == id);



        public void ClearAll() => _students.Clear();



        public bool IsEmpty() => _students.Count == 0;



        public List<Student> SearchByName(string term)

        {

            if (string.IsNullOrEmpty(term)) return new List<Student>();

            return _students.Where(s => s.Name != null && s.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();

        }



        public bool UpdateName(string id, string newName)

        {

            var student = GetById(id);

            if (student == null) return false;

            student.Name = newName;

            return true;

        }



        public List<Student> GetAll() => _students.ToList();



        public Student? GetFirst() => _students.FirstOrDefault();

    }
}



    