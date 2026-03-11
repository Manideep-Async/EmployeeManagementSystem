using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Entities
{
    public class LeaveRequest
    {
        [Key]
        public int LeaveId { get; set; }

        public int EmployeeId { get; set; }

        public string LeaveType { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; }

        public int? ApprovedBy { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
