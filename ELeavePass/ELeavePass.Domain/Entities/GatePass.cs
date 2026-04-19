namespace ELeavePass.Domain.Entities
{
    public class GatePass
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public string Reason { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public DateTime LeaveDate { get; set; }
        public string Status { get; set; } = "Pending";
        public int? FacultyId { get; set; }
        public User? Faculty { get; set; }
        public string? FacultyRemark { get; set; }
        public DateTime? FacultyActionDate { get; set; }
        public int? HodId { get; set; }
        public User? Hod { get; set; }
        public string? HodRemark { get; set; }
        public DateTime? HodActionDate { get; set; }
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}