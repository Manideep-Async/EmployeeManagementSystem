using EmployeeManagement.Core.DTOs;
using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infrastructure.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly AppDbContext _context;

        public AnalyticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStats()
        {
            var today = DateTime.Today;

            return new DashboardStatsDto
            {
                TotalEmployees = await _context.Employees.CountAsync(),

                TotalDepartments = await _context.Departments.CountAsync(),

                PresentToday = await _context.Attendances
                    .CountAsync(a => a.AttendanceDate == today && a.Status == "Present"),

                AbsentToday = await _context.Attendances
                    .CountAsync(a => a.AttendanceDate == today && a.Status == "Absent")
            };
        }

        public async Task<IEnumerable<DepartmentEmployeeCountDto>> GetEmployeeCountByDepartment()
        {
            return await _context.Departments
                .Select(d => new DepartmentEmployeeCountDto
                {
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.DepartmentName,
                    EmployeeCount = _context.Employees.Count(e => e.DepartmentId == d.DepartmentId)
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<MonthlyHiringDto>> GetMonthlyHiringTrend()
        {
            return await _context.Employees
                .GroupBy(e => e.HireDate.Month)
                .Select(g => new MonthlyHiringDto
                {
                    Month = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();
        }

        public async Task<AttendanceSummaryDto> GetAttendanceSummary()
        {
            return new AttendanceSummaryDto
            {
                Present = await _context.Attendances.CountAsync(a => a.Status == "Present"),
                Absent = await _context.Attendances.CountAsync(a => a.Status == "Absent"),
                Leave = await _context.Attendances.CountAsync(a => a.Status == "Leave"),
                HalfDay = await _context.Attendances.CountAsync(a => a.Status == "HalfDay")
            };
        }
    }
}
