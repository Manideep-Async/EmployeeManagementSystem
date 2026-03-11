using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infrastructure.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IGenericRepository<Employee> _repo;

        public EmployeeService(IGenericRepository<Employee> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Employee> GetEmployee(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            await _repo.AddAsync(employee);
            return employee;
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            var emp = await _repo.GetByIdAsync(id);

            if (emp == null)
                return false;

            await _repo.DeleteAsync(emp);

            return true;
        }

        public async Task<Employee> UpdateEmployee(int id, Employee employee)
        {
            var existing = await _repo.GetByIdAsync(id);

            if (existing == null)
                return null;

            existing.FirstName = employee.FirstName;
            existing.LastName = employee.LastName;
            existing.Email = employee.Email;
            existing.Phone = employee.Phone;
            existing.DepartmentId = employee.DepartmentId;
            existing.Designation = employee.Designation;
            existing.Salary = employee.Salary;

            // Optional fields
            existing.EmploymentType = employee.EmploymentType ?? existing.EmploymentType;
            existing.Status = employee.Status ?? existing.Status;

            await _repo.UpdateAsync(existing);

            return existing;
        }
    }
}
