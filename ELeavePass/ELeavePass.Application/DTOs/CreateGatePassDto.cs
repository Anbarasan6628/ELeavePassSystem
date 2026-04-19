namespace ELeavePass.Application.DTOs.GatePass
{
    public class CreateGatePassDto
    {
        public string Reason { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime LeaveDate { get; set; }
    }
}