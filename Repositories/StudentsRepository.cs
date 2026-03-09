using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class StudentsRepository : IStudentsRepository
    {
        private readonly List<Student> students = new();

        public List<Student> LoadStudents()
        {
            students.Clear();
            students.Add(new Student (1, "Juanito", "Juanito@gmail.com"));
            students.Add(new Student(2, "Alfonso", "AlfonsoMangalarga@gmail.com"));
            students.Add(new Student(3, "Nito", "AlfonsoMangalarga@gmail.com"));
            return students;
        }
    }
}
