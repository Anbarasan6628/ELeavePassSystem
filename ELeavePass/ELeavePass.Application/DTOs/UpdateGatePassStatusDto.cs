namespace ELeavePass.Application.DTOs.GatePass
{
    public class UpdateGatePassStatusDto
    {
        public string Status { get; set; } = string.Empty;
        public string? Remark { get; set; }
    }
}