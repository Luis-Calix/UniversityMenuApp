using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
        public class TeachersRepository : ITeachersRepository
        {
            private readonly List<Teachers> teachers = new();

            public List<Teachers> LoadTeachers()
            {
                teachers.Clear();
                teachers.Add(new Teachers(1, "JulioProfe", "JulioProfe@gmail.com"));
                teachers.Add(new Teachers(2, "IngeDavid", "drbenavidez@gmail.com"));
                teachers.Add(new Teachers(3, "Nito", "Nito@gmail.com"));
                return teachers;
            }
        }
    }
