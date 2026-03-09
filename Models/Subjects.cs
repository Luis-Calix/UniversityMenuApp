using CommunityToolkit.Mvvm.ComponentModel;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace UniversityMenuApp.Models
{
    public partial class Subjects : ObservableObject
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private string asignatura = "";

        [ObservableProperty]
        private string docente = "";

        public Subjects(int i, string a, string d)
        {
            Id = i;
            Asignatura = a;
            Docente = d;
        }
    }
}
