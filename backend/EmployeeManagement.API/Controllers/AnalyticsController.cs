using EmployeeManagement.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/analytics")]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _service;

        public AnalyticsController(IAnalyticsService service)
        {
            _service = service;
        }

        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var result = await _service.GetDashboardStats();

            return Ok(result);
        }

        [HttpGet("employee-count-by-department")]
        public async Task<IActionResult> GetEmployeeCountByDepartment()
        {
            var result = await _service.GetEmployeeCountByDepartment();

            return Ok(result);
        }

        [HttpGet("monthly-hiring")]
        public async Task<IActionResult> GetMonthlyHiring()
        {
            var result = await _service.GetMonthlyHiringTrend();

            return Ok(result);
        }

        [HttpGet("attendance-summary")]
        public async Task<IActionResult> GetAttendanceSummary()
        {
            var result = await _service.GetAttendanceSummary();

            return Ok(result);
        }
    }
}
