using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalEmployees { get; set; }

        public int TotalDepartments { get; set; }

        public int PresentToday { get; set; }

        public int AbsentToday { get; set; }
    }
}
