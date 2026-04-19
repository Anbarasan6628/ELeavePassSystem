namespace ELeavePass.Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public int GatePassId { get; set; }
        public GatePass GatePass { get; set; } = null!;
        public string RecipientEmail { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsSent { get; set; }
        public DateTime? SentAt { get; set; }
    }
}