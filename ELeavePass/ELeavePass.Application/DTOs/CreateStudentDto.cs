namespace ELeavePass.Application.DTOs.Student
{
    public class CreateStudentDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public int Year { get; set; }
        public int DepartmentId { get; set; }
        public int? FacultyId { get; set; }
        public string GuardianName { get; set; } = string.Empty;
        public string GuardianEmail { get; set; } = string.Empty;
        public string GuardianPhone { get; set; } = string.Empty;
    }
}