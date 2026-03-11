import { Paper, Typography, Button, Stack } from "@mui/material";
import {
  downloadEmployeesExcel,
  downloadEmployeesPdf,
  downloadAttendanceExcel,
  downloadAttendancePdf
} from "../services/reportService";

export default function Reports(){

  const downloadFile = (data:any, filename:string) => {

    const url = window.URL.createObjectURL(new Blob([data]));

    const link = document.createElement("a");

    link.href = url;

    link.setAttribute("download", filename);

    document.body.appendChild(link);

    link.click();

  };

  const handleEmployeesExcel = async()=>{

    const data = await downloadEmployeesExcel();

    downloadFile(data,"employees.xlsx");

  };

  const handleEmployeesPdf = async()=>{

    const data = await downloadEmployeesPdf();

    downloadFile(data,"employees.pdf");

  };

  const handleAttendanceExcel = async()=>{

    const data = await downloadAttendanceExcel();

    downloadFile(data,"attendance.xlsx");

  };

  const handleAttendancePdf = async()=>{

    const data = await downloadAttendancePdf();

    downloadFile(data,"attendance.pdf");

  };

  return(

    <Paper sx={{padding:3}}>

      <Typography variant="h5" sx={{marginBottom:3}}>
        Reports
      </Typography>

      <Stack spacing={2}>

        <Button
          variant="contained"
          onClick={handleEmployeesExcel}
        >
          Download Employees Excel
        </Button>

        <Button
          variant="contained"
          onClick={handleEmployeesPdf}
        >
          Download Employees PDF
        </Button>

        <Button
          variant="contained"
          onClick={handleAttendanceExcel}
        >
          Download Attendance Excel
        </Button>

        <Button
          variant="contained"
          onClick={handleAttendancePdf}
        >
          Download Attendance PDF
        </Button>

      </Stack>

    </Paper>

  );

}