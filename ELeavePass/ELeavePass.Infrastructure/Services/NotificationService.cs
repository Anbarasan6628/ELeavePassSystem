using ELeavePass.Application.Interfaces;

namespace ELeavePass.Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;

        public NotificationService(IEmailService emailService, ISmsService smsService)
        {
            _emailService = emailService;
            _smsService = smsService;
        }

        public async Task SendGatePassStatusNotificationAsync(
            string studentEmail,
            string studentName,
            string guardianEmail,
            string guardianPhone,
            string status,
            string remark)
        {
            var subject = $"Gate Pass {status} — Anna University";

            var studentBody = $@"
                <h2>Dear {studentName},</h2>
                <p>Your gate pass request has been <strong>{status}</strong>.</p>
                <p><strong>Remark:</strong> {remark ?? "No remarks"}</p>
                <br/>
                <p>Anna University — E-Leave Pass System</p>";

            var guardianBody = $@"
                <h2>Dear Parent/Guardian,</h2>
                <p>Your ward <strong>{studentName}'s</strong> 
                gate pass request has been <strong>{status}</strong>.</p>
                <p><strong>Remark:</strong> {remark ?? "No remarks"}</p>
                <br/>
                <p>Anna University — E-Leave Pass System</p>";

            var smsMessage =
                $"Anna University: {studentName}'s gate pass has been {status}. {remark ?? ""}";

            // Send all 3 notifications simultaneously
            await Task.WhenAll(
                _emailService.SendEmailAsync(studentEmail, subject, studentBody),
                _emailService.SendEmailAsync(guardianEmail, subject, guardianBody),
                _smsService.SendSmsAsync(guardianPhone, smsMessage)
            );
        }
    }
}