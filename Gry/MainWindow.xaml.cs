using System.Windows;
using Gry.Data;
using Gry.Models;

namespace Gry;

public partial class MainWindow : Window
{
    private readonly SchoolDbContext _context;

    public MainWindow()
    {
        InitializeComponent();

        _context = new SchoolDbContext();

        LoadStudents();
    }

    private void LoadStudents()
    {
        StudentsGrid.ItemsSource =
            _context.Students.ToList();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        LoadStudents();
    }

    private void AddStudent_Click(object sender, RoutedEventArgs e)
    {
        Student student = new Student
        {
            FirstName = "Nowy",
            LastName = "Uczeń",
            ClassName = "1A"
        };

        _context.Students.Add(student);

        _context.SaveChanges();

        LoadStudents();
    }
}