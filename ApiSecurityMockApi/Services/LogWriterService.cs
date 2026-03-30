
using System.Globalization;


namespace ApiSecurityMockApi.Services
{
    public class LogWriterService
    {
        private readonly string _logFilePath;

        public LogWriterService()
        {
            var basePath = @"C:\VladRepo\API-Security-App-Sample\SharedData\";
            Directory.CreateDirectory(basePath);

            _logFilePath = Path.Combine(basePath, "api_logs.csv");

            if(!File.Exists(_logFilePath))
            {
                File.WriteAllText(_logFilePath, "timestamp,ip,userId,endpoint,method,status" + Environment.NewLine);
            }
        }

        public void WriteLog(string ip, string userId, string endpoint, string method, int status)
        {
            var timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss",CultureInfo.InvariantCulture);
            var line = $"{timestamp},{ip},{userId},{endpoint},{method},{status}";

            File.AppendAllText(_logFilePath, line + Environment.NewLine); 
        }
    }
}
