namespace ELeavePass.Application.Interfaces
{
    public interface INotificationService
    {
        Task SendGatePassStatusNotificationAsync(
            string studentEmail,
            string studentName,
            string guardianEmail,
            string guardianPhone,
            string status,
            string remark
        );
    }
}