import { useEffect, useState } from "react";
import { Paper, Typography, Box } from "@mui/material";

import {
  getDashboardStats,
  getEmployeeCountByDepartment,
  getAttendanceSummary
} from "../services/analyticsService";

import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  Tooltip,
  CartesianGrid,
  PieChart,
  Pie,
  Cell,
  ResponsiveContainer
} from "recharts";

export default function Dashboard() {

  const [stats,setStats] = useState<any>({});
  const [deptData,setDeptData] = useState<any[]>([]);
  const [attendance,setAttendance] = useState<any>({});

  useEffect(()=>{
    loadData();
  },[]);

  const loadData = async()=>{

    const statsRes = await getDashboardStats();
    setStats(statsRes);

    const deptRes = await getEmployeeCountByDepartment();
    console.log(deptRes);
    setDeptData(deptRes);
    // setDeptData(deptRes.data);

    const attendanceRes = await getAttendanceSummary();
    setAttendance(attendanceRes);
  };

  const attendanceChart = [
    { name:"Present", value:attendance.present || 0 },
    { name:"Absent", value:attendance.absent || 0 },
    { name:"Leave", value:attendance.leave || 0 },
    { name:"HalfDay", value:attendance.halfDay || 0 }
  ];

  const COLORS = ["#4caf50","#f44336","#ff9800","#2196f3"];

  return(

    <Box sx={{p:3}}>

      <Typography variant="h4" sx={{mb:3}}>
        Dashboard
      </Typography>


      {/* Top Cards */}
      <Box
        sx={{
          display:"grid",
          gridTemplateColumns:"repeat(auto-fit,minmax(200px,1fr))",
          gap:3,
          mb:4
        }}
      >

        <Paper sx={{p:3}}>
          <Typography color="text.secondary">
            Total Employees
          </Typography>

          <Typography variant="h4">
            {stats.totalEmployees || 0}
          </Typography>
        </Paper>

        <Paper sx={{p:3}}>
          <Typography color="text.secondary">
            Total Departments
          </Typography>

          <Typography variant="h4">
            {stats.totalDepartments || 0}
          </Typography>
        </Paper>

      </Box>



      {/* Charts Section */}
      <Box
        sx={{
          display:"grid",
          gridTemplateColumns:"repeat(auto-fit,minmax(400px,1fr))",
          gap:3
        }}
      >

        {/* Department Chart */}
        <Paper sx={{p:3}}>

          <Typography variant="h6" sx={{mb:2}}>
            Employees by Department
          </Typography>

         <ResponsiveContainer width="100%" height={300}>
          <BarChart data={deptData}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="departmentName" />
            <YAxis />
            <Tooltip />
            <Bar dataKey="employeeCount" fill="#1976d2" />
          </BarChart>
        </ResponsiveContainer>

        </Paper>


        {/* Attendance Chart */}
        <Paper sx={{p:3}}>

          <Typography variant="h6" sx={{mb:2}}>
            Attendance Summary
          </Typography>

          <ResponsiveContainer width="100%" height={300}>

            <PieChart>

              <Pie
                data={attendanceChart}
                dataKey="value"
                nameKey="name"
                outerRadius={100}
                label
              >

                {attendanceChart.map((_,index)=>(
                  <Cell key={index} fill={COLORS[index]}/>
                ))}

              </Pie>

              <Tooltip/>

            </PieChart>

          </ResponsiveContainer>

        </Paper>

      </Box>

    </Box>
  );
}