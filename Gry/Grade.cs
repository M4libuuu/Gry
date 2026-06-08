namespace Gry.Models;

public class Grade
{
    public int Id { get; set; }

    public decimal GradeValue { get; set; }

    public DateTime GradeDate { get; set; }

    public int StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public int SubjectId { get; set; }

    public Subject Subject { get; set; } = null!;
}