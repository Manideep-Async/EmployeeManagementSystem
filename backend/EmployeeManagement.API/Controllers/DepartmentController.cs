using EmployeeManagement.Core.DTOs;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Core.Responses;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/departments")]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;

        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _service.GetDepartments();

            return Ok(ApiResponse<object>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartment(int id)
        {
            var dept = await _service.GetDepartment(id);

            if (dept == null)
                return NotFound(ApiResponse<string>.Fail("Department not found"));

            return Ok(ApiResponse<object>.SuccessResponse(dept));
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment(CreateDepartmentRequest request)
        {
            var dept = new Department
            {
                DepartmentName = request.DepartmentName,
                Description = request.Description
            };

            var result = await _service.CreateDepartment(dept);

            return Ok(ApiResponse<object>.SuccessResponse(result, "Department created"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, CreateDepartmentRequest request)
        {
            var dept = new Department
            {
                DepartmentName = request.DepartmentName,
                Description = request.Description
            };

            var result = await _service.UpdateDepartment(id, dept);

            if (result == null)
                return NotFound(ApiResponse<string>.Fail("Department not found"));

            return Ok(ApiResponse<object>.SuccessResponse(result, "Department updated"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var deleted = await _service.DeleteDepartment(id);

            if (!deleted)
                return NotFound(ApiResponse<string>.Fail("Department not found"));

            return Ok(ApiResponse<string>.SuccessResponse(null, "Department deleted"));
        }
    }
}
