namespace ELeavePass.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public Student? Student { get; set; }
        public ICollection<GatePass> ApprovedPasses { get; set; } = new List<GatePass>();
    }
}