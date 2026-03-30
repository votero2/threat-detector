using Microsoft.AspNetCore.Mvc;
using ApiSecurityMockApi.Services;

namespace ApiSecurityMockApi.Controllers
{
    [ApiController]
    [Route("api")]
    public class SecurityTestController : ControllerBase
    {
        private readonly LogWriterService _logWriter;

        public SecurityTestController(LogWriterService logWriter)
        {
            _logWriter = logWriter;
        }

        [HttpPost]
        public IActionResult Login([FromQuery] string userId = "u1", [FromQuery] bool success = true)
        {
            var ip = GetClientIp();

            if (!success)
            {
                _logWriter.WriteLog(ip, userId, "/api/login", "POST", 401);
                return Unauthorized(new { message = "Login Failed" });
            }

            _logWriter.WriteLog(ip, userId, "/api/login", "POST", 200);
            return Ok(new { message = "Login successful" });
        }

        [HttpGet("clients/{id}")]
        public IActionResult GetClient(int id, [FromQuery] string userId = "u1")
        {
            var ip = GetClientIp();

            _logWriter.WriteLog(ip, userId, $"/api/clients/{id}", "GET", 200);

            return Ok(new
            {
                clientId = id,
                clientName = $"Client {id}",
                requestedBy = userId
            });
        }

        [HttpGet("simulate/scraping")]
        public IActionResult SimulateScraping([FromQuery] string userId = "u1")
        {
            var ip = GetClientIp();

            for (int i = 1001; i <= 1005; i++)
            {
                _logWriter.WriteLog(ip, userId, $"/api/clients/{i}", "GET", 200);
            }

            return Ok(new { message = "Scraping simulation complete" });
        }

        [HttpGet("simulate/bruteforce")]
        public IActionResult SimulateBruteForce([FromQuery] string userId = "u1")
        {
            var ip = GetClientIp() ;

            for (int i = 0; i < 3; i++)
            {
                _logWriter.WriteLog(ip, userId, "/api/login", "POST", 401);
            }

            _logWriter.WriteLog(ip, userId, "/api/login", "POST", 200);

            return Ok(new { message = "Brute force simulation complete" });
        }

        private string GetClientIp() {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        }
    }
}
