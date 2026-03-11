using EmployeeManagement.Core.Entities;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Controllers
{
    [ApiController]
    [Route("api/salary")]
    public class SalaryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SalaryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPayments()
        {
            var payments = await _context.SalaryPayments.ToListAsync();

            return Ok(payments);
        }

        [HttpPost]
        public async Task<IActionResult> AddPayment(SalaryPayment payment)
        {
            _context.SalaryPayments.Add(payment);

            await _context.SaveChangesAsync();

            return Ok(payment);
        }
    }
}
