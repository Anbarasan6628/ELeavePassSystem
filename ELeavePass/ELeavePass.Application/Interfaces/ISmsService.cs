namespace ELeavePass.Application.Interfaces
{
    public interface ISmsService
    {
        Task SendSmsAsync(string mobileNumber, string message);
    }
}