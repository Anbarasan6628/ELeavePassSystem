namespace ELeavePass.Application.DTOs.GatePass
{
    public class GatePassResponseDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public DateTime LeaveDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? FacultyName { get; set; }
        public string? FacultyRemark { get; set; }
        public DateTime? FacultyActionDate { get; set; }
        public string? HodName { get; set; }
        public string? HodRemark { get; set; }
        public DateTime? HodActionDate { get; set; }
        public double AttendancePercentage { get; set; }
    }
}