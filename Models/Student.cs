using CommunityToolkit.Mvvm.ComponentModel;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

namespace UniversityMenuApp.Models;

public partial class Student : ObservableObject
{
    [ObservableProperty]
    private int id;

    [ObservableProperty]
    private string fullName = "";

    [ObservableProperty]
    private string email = "";

    public Student(int i, string f, string e)
    {
        Id = i;
        FullName = f;
        Email = e;
    }
}
