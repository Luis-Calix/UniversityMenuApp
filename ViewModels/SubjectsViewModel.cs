using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Security.Cryptography.Xml;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class SubjectsViewModel : ObservableObject
{
    private readonly ISubjectsRepository repository;

    [ObservableProperty]
    private ObservableCollection<Subjects> subjects = new();

    [ObservableProperty]
    private Subjects? selectedSubject;

    [ObservableProperty]
    private string asignatura = "";

    [ObservableProperty]
    private string docente = "";

    public SubjectsViewModel()
    {
        repository = new SubjectsRepository();
        LoadSubjects();
    }

    private void LoadSubjects()
    {
        Subjects = new ObservableCollection<Subjects>(repository.LoadSubjects());
    }

    partial void OnSelectedSubjectChanged(Subjects? value)
    {
        if (value == null) return;

        Asignatura = value.Asignatura;
        Docente = value.Docente;
    }

    [RelayCommand]
    private void AddSubject()
    {
        if (string.IsNullOrWhiteSpace(Asignatura) || string.IsNullOrWhiteSpace(Docente))
            return;

        int id = Subjects.Any() ? Subjects.Max(x => x.Id) + 1 : 1;

        Subjects.Add(new Subjects(id, Asignatura, Docente));

        Asignatura = "";
        Docente = "";
    }

    [RelayCommand]
    private void UpdateSubject()
    {
        if (SelectedSubject == null)
            return;

        SelectedSubject.Asignatura = Asignatura;
        SelectedSubject.Docente = Docente;
    }

    [RelayCommand]
    private void DeleteSubject()
    {
        if (SelectedSubject == null)
            return;

        Subjects.Remove(SelectedSubject);

        Asignatura = "";
        Docente = "";
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = "Subjects.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Subjects");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Asignatura";
        ws.Cell(1, 3).Value = "Docente";

        ws.Row(1).Style.Font.Bold = true;

        int row = 2;

        foreach (var s in Subjects)
        {
            ws.Cell(row, 1).Value = s.Id;
            ws.Cell(row, 2).Value = s.Asignatura;
            ws.Cell(row, 3).Value = s.Docente;
            row++;
        }

        ws.Columns().AdjustToContents();

        wb.SaveAs(dialog.FileName);
    }
}