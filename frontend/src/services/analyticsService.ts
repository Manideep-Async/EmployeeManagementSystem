import api from "../api/axios";

export const getDashboardStats = async () => {
  const res = await api.get("/analytics/dashboard-stats");
  return res.data;
};

export const getEmployeeCountByDepartment = async () => {
  const res = await api.get("/analytics/employee-count-by-department");
  return res.data;
};

export const getMonthlyHiring = async () => {
  const res = await api.get("/analytics/monthly-hiring");
  return res.data;
};

export const getAttendanceSummary = async () => {
  const res = await api.get("/analytics/attendance-summary");
  return res.data;
};