namespace ELeavePass.Application.DTOs.Attendance
{
    public class AttendanceResponseDto
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }
}