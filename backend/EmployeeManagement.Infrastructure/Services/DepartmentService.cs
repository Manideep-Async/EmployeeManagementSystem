using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infrastructure.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IGenericRepository<Department> _repo;

        public DepartmentService(IGenericRepository<Department> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Department>> GetDepartments()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Department> GetDepartment(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Department> CreateDepartment(Department department)
        {
            await _repo.AddAsync(department);
            return department;
        }

        public async Task<Department> UpdateDepartment(int id, Department department)
        {
            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return null;

            existing.DepartmentName = department.DepartmentName;
            existing.Description = department.Description;

            await _repo.UpdateAsync(existing);

            return existing;
        }

        public async Task<bool> DeleteDepartment(int id)
        {
            var dept = await _repo.GetByIdAsync(id);

            if (dept == null)
                return false;

            await _repo.DeleteAsync(dept);

            return true;
        }
    }
}
