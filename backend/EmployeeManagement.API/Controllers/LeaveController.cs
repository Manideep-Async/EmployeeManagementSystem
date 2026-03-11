using EmployeeManagement.Core.DTOs;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/leaves")]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _service;

        public LeaveController(ILeaveService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaves()
        {
            var result = await _service.GetLeaves();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLeave(CreateLeaveRequestDto request)
        {
            var leave = new LeaveRequest
            {
                EmployeeId = request.EmployeeId,
                LeaveType = request.LeaveType,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            var result = await _service.CreateLeave(leave);

            return Ok(result);
        }
    }
}
