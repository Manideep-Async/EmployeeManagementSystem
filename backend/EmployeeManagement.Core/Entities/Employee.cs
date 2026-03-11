using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string EmployeeCode { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public int DepartmentId { get; set; }

        public int? ManagerId { get; set; }

        public string Designation { get; set; }

        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

        public string EmploymentType { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }



        // Navigation
        public ICollection<Attendance> Attendances { get; set; }
    }
}
