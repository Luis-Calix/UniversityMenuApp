using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;


public partial class StudentsViewModel : ObservableObject
{

    private readonly IStudentsRepository repository;

    [ObservableProperty]
    private ObservableCollection<Student> students = new();

    [ObservableProperty]
    private Student? selectedStudent;

    partial void OnSelectedStudentChanged(Student? value)
    {
        if (value == null) return;

        NombreCompleto = value.FullName;
        Email = value.Email;
    }

    [RelayCommand]
    private void AddStudent()
    {
        if (string.IsNullOrWhiteSpace(NombreCompleto) || string.IsNullOrWhiteSpace(Email))
            return;

        int newId = Students.Any() ? Students.Max(x => x.Id) + 1 : 1;

        Students.Add(new Student(newId, NombreCompleto, Email));

        NombreCompleto = "";
        Email = "";
    }

    [RelayCommand]
    private void UpdateStudent()
    {
        if (SelectedStudent == null)
            return;

        SelectedStudent.FullName = NombreCompleto;
        SelectedStudent.Email = Email;

        OnPropertyChanged(nameof(Students));
    }

    [RelayCommand]
    private void DeleteStudent()
    {
        if (SelectedStudent == null)
            return;

        Students.Remove(SelectedStudent);

        NombreCompleto = "";
        Email = "";
    }

    [ObservableProperty]
    private string nombreCompleto = "";

    [ObservableProperty]
    private string email = "";

    public StudentsViewModel()
    {
        repository = new StudentsRepository();
        LoadStudents();
    }

    private void LoadStudents()
    {
        Students = new ObservableCollection<Student>(repository.LoadStudents());
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel Woorkbook (*.xlsx)|*.xlsx",
            FileName = "Students.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Students");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Nombre";
        ws.Cell(1, 3).Value = "Email";
        ws.Row(1).Style.Font.Bold = true;

        int row = 2;
        foreach (var x in Students)
        {
            ws.Cell(row, 1).Value = x.Id;
            ws.Cell(row, 2).Value = x.FullName;
            ws.Cell(row, 3).Value = x.Email;
            row++;
        }
        
        ws.Columns().AdjustToContents();
        wb.SaveAs(dialog.FileName);
    }
}




