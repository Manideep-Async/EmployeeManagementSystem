using EmployeeManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetEmployees();

        Task<Employee> GetEmployee(int id);

        Task<Employee> CreateEmployee(Employee employee);

        Task<bool> DeleteEmployee(int id);
        Task<Employee> UpdateEmployee(int id, Employee employee);

    }
}
