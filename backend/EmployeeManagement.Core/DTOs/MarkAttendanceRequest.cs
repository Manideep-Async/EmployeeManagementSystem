using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.DTOs
{
    public class MarkAttendanceRequest
    {
        public int EmployeeId { get; set; }

        public DateTime AttendanceDate { get; set; }

        public TimeSpan CheckInTime { get; set; }

        public TimeSpan CheckOutTime { get; set; }

        public string Status { get; set; }
    }
}
