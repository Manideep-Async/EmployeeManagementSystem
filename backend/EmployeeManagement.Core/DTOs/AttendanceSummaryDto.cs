using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.DTOs
{
    public class AttendanceSummaryDto
    {
        public int Present { get; set; }

        public int Absent { get; set; }

        public int Leave { get; set; }

        public int HalfDay { get; set; }
    }
}
