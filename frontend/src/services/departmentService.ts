import api from "../api/axios";

export const getDepartments = async () => {
  const res = await api.get("/departments");
  return res.data;
};

export const createDepartment = async (data:any) => {
  const res = await api.post("/departments", data);
  return res.data;
};

export const updateDepartment = async (id:number, data:any) => {
  const res = await api.put(`/departments/${id}`, data);
  return res.data;
};

export const deleteDepartment = async (id:number) => {
  const res = await api.delete(`/departments/${id}`);
  return res.data;
};