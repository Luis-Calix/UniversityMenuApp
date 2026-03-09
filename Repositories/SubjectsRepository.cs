using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class SubjectsRepository : ISubjectsRepository
    {
        private readonly List<Subjects> subjects = new();

        public List<Subjects> LoadSubjects()
        {
            subjects.Clear();
            subjects.Add(new Subjects(1, "Matemáticas", "Julio Profe"));
            subjects.Add(new Subjects(2, "Programación estructurada I", "David Benavidez"));
            subjects.Add(new Subjects(3, "Redes I", "David Benavidez"));
            return subjects;
        }
    }
}
