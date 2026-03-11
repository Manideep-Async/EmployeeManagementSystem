using EmployeeManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Interfaces
{
    public interface IAttendanceService
    {
        Task<Attendance> MarkAttendance(Attendance attendance);

        Task<IEnumerable<Attendance>> GetAttendance();

        Task<IEnumerable<Attendance>> GetEmployeeAttendance(int employeeId);

        Task<bool> DeleteAttendance(int id);
    }

}
