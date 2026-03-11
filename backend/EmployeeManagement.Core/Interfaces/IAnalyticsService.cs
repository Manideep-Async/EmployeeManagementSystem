using EmployeeManagement.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Interfaces
{
    public interface IAnalyticsService
    {
        Task<DashboardStatsDto> GetDashboardStats();

        Task<IEnumerable<DepartmentEmployeeCountDto>> GetEmployeeCountByDepartment();

        Task<IEnumerable<MonthlyHiringDto>> GetMonthlyHiringTrend();

        Task<AttendanceSummaryDto> GetAttendanceSummary();
    }
}
