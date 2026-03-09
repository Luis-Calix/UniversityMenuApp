using CommunityToolkit.Mvvm.ComponentModel;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityMenuApp.Models
{
    public partial class Teachers : ObservableObject
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private string fullName = "";

        [ObservableProperty]
        private string email = "";

        public Teachers(int id, string name, string email)
        {
            Id = id;
            FullName = name;
            Email = email;
        }
    }
}
