import { BrowserRouter, Routes, Route } from "react-router-dom";
import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";
import Employees from "./pages/Employees";
import Departments from "./pages/Departments";
import Attendance from "./pages/Attendance";
import Reports from "./pages/Reports";
import DashboardLayout from "./layouts/DashboardLayout";
import Salary from "./pages/Salary";

function App() {

  return (

    <BrowserRouter>

      <Routes>

        <Route path="/" element={<Login />} />

        <Route path="/dashboard" element={<DashboardLayout><Dashboard/></DashboardLayout>} />

        <Route path="/employees" element={<DashboardLayout><Employees/></DashboardLayout>} />

        <Route path="/departments" element={<DashboardLayout><Departments/></DashboardLayout>} />

        <Route path="/attendance" element={<DashboardLayout><Attendance/></DashboardLayout>} />

        <Route path="/reports" element={<DashboardLayout><Reports/></DashboardLayout>} />
        <Route path="/salary" element={<DashboardLayout><Salary/></DashboardLayout>} />

      </Routes>

    </BrowserRouter>

  );

}

export default App;