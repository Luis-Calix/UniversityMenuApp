using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;
using ClosedXML.Excel;
using Microsoft.Win32;

namespace UniversityMenuApp.ViewModels;

public partial class TeachersViewModel : ObservableObject
{
    private readonly ITeachersRepository repository;

    [ObservableProperty]
    private ObservableCollection<Teachers> teachers = new();

    [ObservableProperty]
    private Teachers? selectedTeacher;

    [ObservableProperty]
    private string nombreCompleto = "";

    [ObservableProperty]
    private string email = "";

    public TeachersViewModel()
    {
        repository = new TeachersRepository();
        LoadTeachers();
    }

    private void LoadTeachers()
    {
        Teachers = new ObservableCollection<Teachers>(repository.LoadTeachers());
    }

    partial void OnSelectedTeacherChanged(Teachers? value)
    {
        if (value == null) return;

        NombreCompleto = value.FullName;
        Email = value.Email;
    }

    [RelayCommand]
    private void AddTeacher()
    {
        int id = Teachers.Any() ? Teachers.Max(x => x.Id) + 1 : 1;

        Teachers.Add(new Teachers(id, NombreCompleto, Email));

        NombreCompleto = "";
        Email = "";
    }

    [RelayCommand]
    private void UpdateTeacher()
    {
        if (SelectedTeacher == null) return;

        SelectedTeacher.FullName = NombreCompleto;
        SelectedTeacher.Email = Email;
    }

    [RelayCommand]
    private void DeleteTeacher()
    {
        if (SelectedTeacher == null) return;

        Teachers.Remove(SelectedTeacher);

        NombreCompleto = "";
        Email = "";
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = "Teachers.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Teachers");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Nombre";
        ws.Cell(1, 3).Value = "Email";

        ws.Row(1).Style.Font.Bold = true;

        int row = 2;

        foreach (var t in Teachers)
        {
            ws.Cell(row, 1).Value = t.Id;
            ws.Cell(row, 2).Value = t.FullName;
            ws.Cell(row, 3).Value = t.Email;
            row++;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(dialog.FileName);
    }
}
