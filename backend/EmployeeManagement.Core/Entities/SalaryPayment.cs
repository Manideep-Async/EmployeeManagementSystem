using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Entities
{
    public class SalaryPayment
    {
        [Key]
        public int PaymentId { get; set; }

        public int EmployeeId { get; set; }

        public int PaymentMonth { get; set; }

        public int PaymentYear { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal Bonus { get; set; }

        public decimal Deductions { get; set; }

        public decimal NetSalary { get; set; }

        public DateTime PaymentDate { get; set; }
    }
}
