using System.Collections.ObjectModel;
using System.Windows.Input;
using Gry.Commands;
using Gry.Data;
using Gry.Models;

namespace Gry.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly SchoolDbContext _context;
    private ObservableCollection<Student> _students = [];

    // Kolekcja powiązana z DataGridem (automatycznie odświeża widok przy dodaniu/usunięciu)
    public ObservableCollection<Student> Students
    {
        get => _students;
        set
        {
            _students = value;
            OnPropertyChanged();
        }
    }

    // Komendy dla przycisków
    public ICommand LoadStudentsCommand { get; }
    public ICommand AddStudentCommand { get; }

    public MainWindowViewModel()
    {
        _context = new SchoolDbContext();

        // Inicjalizacja komend
        LoadStudentsCommand = new RelayCommand(LoadStudents);
        AddStudentCommand = new RelayCommand(AddStudent);

        // Pierwsze załadowanie danych
        LoadStudents();
    }

    private void LoadStudents()
    {
        var studentsList = _context.Students.ToList();
        Students = new ObservableCollection<Student>(studentsList);
    }

    private void AddStudent()
    {
        var student = new Student
        {
            FirstName = "Nowy",
            LastName = "Uczeń",
            ClassName = "1A"
        };

        _context.Students.Add(student);
        _context.SaveChanges();

        // Ponowne załadowanie danych
        LoadStudents();
    }
}