using ELeavePass.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace ELeavePass.Infrastructure.Services
{
    public class SmsService : ISmsService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public SmsService(IConfiguration config, HttpClient httpClient)
        {
            _config = config;
            _httpClient = httpClient;
        }

        public async Task SendSmsAsync(string mobileNumber, string message)
        {
            var apiKey = _config["Fast2SMS:ApiKey"];

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("authorization", apiKey!),
                new KeyValuePair<string, string>("message", message),
                new KeyValuePair<string, string>("language", "english"),
                new KeyValuePair<string, string>("route", "q"),
                new KeyValuePair<string, string>("numbers", mobileNumber),
            });

            await _httpClient.PostAsync(
                "https://www.fast2sms.com/dev/bulkV2",
                content
            );
        }
    }
}