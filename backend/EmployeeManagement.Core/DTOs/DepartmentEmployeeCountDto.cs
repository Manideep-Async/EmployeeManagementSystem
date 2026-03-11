using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.DTOs
{
    public class DepartmentEmployeeCountDto
    {
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public int EmployeeCount { get; set; }
    }
}
