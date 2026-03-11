import api from "../api/axios";

export const getAttendance = async () => {
  const res = await api.get("/attendance");
  return res.data;
};

export const markAttendance = async (data:any) => {
  const res = await api.post("/attendance/mark", data);
  return res.data;
};

export const deleteAttendance = async (id:number) => {
  const res = await api.delete(`/attendance/${id}`);
  return res.data;
};