namespace EduHub.Api.Entities;

public class Course
{
    public int Id { get; set; }

    public string CourseName { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public DateTime CreatedAt { get; set; }
}