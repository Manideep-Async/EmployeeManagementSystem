import api from "../api/axios";

export const getSalaryPayments = async () => {
  const res = await api.get("/salary");
  return res.data;
};

export const addSalaryPayment = async (data:any) => {
  const res = await api.post("/salary", data);
  return res.data;
};