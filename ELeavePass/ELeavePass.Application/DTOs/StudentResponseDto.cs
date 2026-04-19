namespace ELeavePass.Application.DTOs.Student
{
    public class StudentResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Department { get; set; } = string.Empty;
        public string GuardianName { get; set; } = string.Empty;
        public string GuardianEmail { get; set; } = string.Empty;
        public string GuardianPhone { get; set; } = string.Empty;
        public List<AttendanceSubjectDto> Attendance { get; set; } = new();
    }

    public class AttendanceSubjectDto
    {
        public string Subject { get; set; } = string.Empty;
        public int Total { get; set; }
        public int Present { get; set; }
        public double Percentage { get; set; }
    }
}