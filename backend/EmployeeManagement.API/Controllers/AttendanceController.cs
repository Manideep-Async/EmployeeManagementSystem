using EmployeeManagement.Core.DTOs;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Core.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/attendance")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;

        public AttendanceController(IAttendanceService service)
        {
            _service = service;
        }

        [HttpPost("mark")]
        public async Task<IActionResult> MarkAttendance(MarkAttendanceRequest request)
        {
            var attendance = new Attendance
            {
                EmployeeId = request.EmployeeId,
                AttendanceDate = request.AttendanceDate,
                CheckInTime = request.CheckInTime,
                CheckOutTime = request.CheckOutTime,
                Status = request.Status
            };

            var result = await _service.MarkAttendance(attendance);

            return Ok(ApiResponse<object>.SuccessResponse(result, "Attendance marked"));
        }

        [HttpGet]
        public async Task<IActionResult> GetAttendance()
        {
            var result = await _service.GetAttendance();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetEmployeeAttendance(int employeeId)
        {
            var result = await _service.GetEmployeeAttendance(employeeId);

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            var deleted = await _service.DeleteAttendance(id);

            if (!deleted)
                return NotFound(ApiResponse<string>.Fail("Attendance not found"));

            return Ok(ApiResponse<string>.SuccessResponse(null, "Attendance deleted"));
        }
    }
}
