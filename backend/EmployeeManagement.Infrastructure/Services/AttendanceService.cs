using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infrastructure.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IGenericRepository<Attendance> _repo;

        public AttendanceService(IGenericRepository<Attendance> repo)
        {
            _repo = repo;
        }

        public async Task<Attendance> MarkAttendance(Attendance attendance)
        {
            await _repo.AddAsync(attendance);

            return attendance;
        }

        public async Task<IEnumerable<Attendance>> GetAttendance()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<IEnumerable<Attendance>> GetEmployeeAttendance(int employeeId)
        {
            var list = await _repo.GetAllAsync();

            return list.Where(x => x.EmployeeId == employeeId);
        }

        public async Task<bool> DeleteAttendance(int id)
        {
            var record = await _repo.GetByIdAsync(id);

            if (record == null)
                return false;

            await _repo.DeleteAsync(record);

            return true;
        }
    }
}
