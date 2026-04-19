using ELeavePass.Domain.Entities;

public class Student
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string RollNumber { get; set; } = string.Empty;
    public int Year { get; set; }
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;
    public int? FacultyId { get; set; }
    public User? Faculty { get; set; }
    public string GuardianName { get; set; } = string.Empty;
    public string GuardianEmail { get; set; } = string.Empty;
    public string GuardianPhone { get; set; } = string.Empty;
    public ICollection<GatePass> GatePasses { get; set; } = new List<GatePass>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}