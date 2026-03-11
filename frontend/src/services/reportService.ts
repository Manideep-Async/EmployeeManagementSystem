import api from "../api/axios";

export const downloadEmployeesExcel = async () => {
  const res = await api.get("/reports/employees/excel", {
    responseType: "blob"
  });
  return res.data;
};

export const downloadEmployeesPdf = async () => {
  const res = await api.get("/reports/employees/pdf", {
    responseType: "blob"
  });
  return res.data;
};

export const downloadAttendanceExcel = async () => {
  const res = await api.get("/reports/attendance/excel", {
    responseType: "blob"
  });
  return res.data;
};

export const downloadAttendancePdf = async () => {
  const res = await api.get("/reports/attendance/pdf", {
    responseType: "blob"
  });
  return res.data;
};