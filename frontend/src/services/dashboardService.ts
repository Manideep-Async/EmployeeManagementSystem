import api from "../api/axios";

export const getDashboardStats = async () => {

  const response = await api.get("/analytics/dashboard-stats");

  return response.data;

};