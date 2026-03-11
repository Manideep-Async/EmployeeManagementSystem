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
    [Route("api/employees")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _service.GetEmployees();

            return Ok(ApiResponse<object>.SuccessResponse(employees));
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var emp = await _service.GetEmployee(id);

            if (emp == null)
                return NotFound(ApiResponse<string>.Fail("Employee not found"));

            return Ok(ApiResponse<object>.SuccessResponse(emp));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeRequest request)
        {
            var emp = new Employee
            {
                EmployeeCode = "EMP-" + Guid.NewGuid().ToString().Substring(0, 6),

                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                DepartmentId = request.DepartmentId,
                Designation = request.Designation,
                Salary = request.Salary,

                HireDate = DateTime.Now,

                EmploymentType = "FullTime",
                Status = "Active",

                CreatedAt = DateTime.Now
            };

            var result = await _service.CreateEmployee(emp);

            return Ok(ApiResponse<object>.SuccessResponse(result, "Employee created"));
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted = await _service.DeleteEmployee(id);

            if (!deleted)
                return NotFound(ApiResponse<string>.Fail("Employee not found"));

            return Ok(ApiResponse<string>.SuccessResponse(null, "Employee deleted"));
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, CreateEmployeeRequest request)
        {
            var emp = new Employee
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                DepartmentId = request.DepartmentId,
                Designation = request.Designation,
                Salary = request.Salary,

                EmploymentType = "FullTime",
                Status = "Active"
            };

            var result = await _service.UpdateEmployee(id, emp);

            if (result == null)
                return NotFound(ApiResponse<string>.Fail("Employee not found"));

            return Ok(ApiResponse<object>.SuccessResponse(result, "Employee updated"));
        }
    }
}
