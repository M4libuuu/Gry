using Gry.Models;
using Microsoft.EntityFrameworkCore;

namespace Gry.Data;

public class SchoolDbContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();

    public DbSet<Subject> Subjects => Set<Subject>();

    public DbSet<Grade> Grades => Set<Grade>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=.\SQLEXPRESS;Database=Gry;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}