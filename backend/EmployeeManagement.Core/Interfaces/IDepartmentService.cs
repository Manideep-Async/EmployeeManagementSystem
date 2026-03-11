using EmployeeManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetDepartments();

        Task<Department> GetDepartment(int id);

        Task<Department> CreateDepartment(Department department);

        Task<Department> UpdateDepartment(int id, Department department);

        Task<bool> DeleteDepartment(int id);
    }
}
