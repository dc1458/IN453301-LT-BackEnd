

namespace EduHub.Api.Entities;

public class Registration
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public int CourseId { get; set; }

    public string Status { get; set; } = "pending";

    public DateTime RegisteredAt { get; set; }

    // Navigation Properties
    public Member Member { get; set; } = null!;

    public Course Course { get; set; } = null!;
}