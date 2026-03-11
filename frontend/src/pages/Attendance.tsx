import { useEffect, useState } from "react";
import {
  Paper,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  Typography,
  Button,
  TextField,
  Stack,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Select,
  MenuItem,
  FormControl,
  InputLabel
} from "@mui/material";

import { getAttendance, markAttendance, deleteAttendance } from "../services/attendanceService";
import { getEmployees } from "../services/employeeService";

export default function Attendance(){

  const [attendance,setAttendance] = useState<any[]>([]);
  const [employees,setEmployees] = useState<any[]>([]);

  const [open,setOpen] = useState(false);

  const [formData,setFormData] = useState<any>({
    employeeId:"",
    attendanceDate:"",
    checkInTime:"",
    checkOutTime:"",
    status:"Present"
  });

  useEffect(()=>{

    loadAttendance();
    loadEmployees();

  },[]);

  const loadAttendance = async()=>{

    const res = await getAttendance();

    setAttendance(res.data);

  };

  const loadEmployees = async()=>{

    const res = await getEmployees();

    setEmployees(res.data);

  };

  const handleOpen = ()=>{

    setFormData({
      employeeId:"",
      attendanceDate:"",
      checkInTime:"",
      checkOutTime:"",
      status:"Present"
    });

    setOpen(true);

  };

  const handleClose = ()=>{

    setOpen(false);

  };

  const handleChange = (e:any)=>{

    setFormData({
      ...formData,
      [e.target.name]:e.target.value
    });

  };

 const handleSave = async () => {
  try {

    const payload = {
      employeeId: Number(formData.employeeId),
      attendanceDate: formData.attendanceDate,
      checkInTime: formData.checkInTime ? formData.checkInTime + ":00" : null,
      checkOutTime: formData.checkOutTime ? formData.checkOutTime + ":00" : null,
      status: formData.status
    };

    await markAttendance(payload);

    handleClose();
    loadAttendance();

  } catch (error) {
    console.error(error);
    alert("Failed to mark attendance");
  }
};

  const handleDelete = async(id:number)=>{

    if(!window.confirm("Delete attendance?")) return;

    await deleteAttendance(id);

    loadAttendance();

  };

  return(

    <Paper sx={{padding:3}}>

      <Typography variant="h5" sx={{marginBottom:2}}>
        Attendance
      </Typography>

      <Button
        variant="contained"
        sx={{marginBottom:2}}
        onClick={handleOpen}
      >
        Mark Attendance
      </Button>

      <Table>

        <TableHead>

          <TableRow>
            <TableCell>ID</TableCell>
            <TableCell>Employee</TableCell>
            <TableCell>Date</TableCell>
            <TableCell>Status</TableCell>
            <TableCell>Check In</TableCell>
            <TableCell>Check Out</TableCell>
            <TableCell>Actions</TableCell>
          </TableRow>

        </TableHead>

        <TableBody>

          {attendance.map((att)=>{

            const emp = employees.find(
              e => e.employeeId === att.employeeId
            );

            return(

              <TableRow key={att.attendanceId}>

                <TableCell>{att.attendanceId}</TableCell>

                <TableCell>
                  {emp ? emp.firstName + " " + emp.lastName : ""}
                </TableCell>

                <TableCell>{att.attendanceDate}</TableCell>

                <TableCell>{att.status}</TableCell>

                <TableCell>{att.checkInTime}</TableCell>

                <TableCell>{att.checkOutTime}</TableCell>

                <TableCell>

                  <Button
                    size="small"
                    color="error"
                    variant="outlined"
                    onClick={()=>handleDelete(att.attendanceId)}
                  >
                    Delete
                  </Button>

                </TableCell>

              </TableRow>

            )

          })}

        </TableBody>

      </Table>


      <Dialog open={open} onClose={handleClose}>

        <DialogTitle>
          Mark Attendance
        </DialogTitle>

        <DialogContent>

          <FormControl fullWidth margin="normal">

            <InputLabel>Employee</InputLabel>

            <Select
              name="employeeId"
              value={formData.employeeId}
              onChange={handleChange}
            >

              {employees.map((emp)=>(
                <MenuItem
                  key={emp.employeeId}
                  value={emp.employeeId}
                >
                  {emp.firstName} {emp.lastName}
                </MenuItem>
              ))}

            </Select>

          </FormControl>

          <TextField
            type="date"
            name="attendanceDate"
            fullWidth
            margin="normal"
            value={formData.attendanceDate}
            onChange={handleChange}
          />

          <TextField
            type="time"
            name="checkInTime"
            fullWidth
            margin="normal"
            value={formData.checkInTime}
            onChange={handleChange}
          />

          <TextField
            type="time"
            name="checkOutTime"
            fullWidth
            margin="normal"
            value={formData.checkOutTime}
            onChange={handleChange}
          />

          <FormControl fullWidth margin="normal">

            <InputLabel>Status</InputLabel>

            <Select
              name="status"
              value={formData.status}
              onChange={handleChange}
            >

              <MenuItem value="Present">Present</MenuItem>
              <MenuItem value="Absent">Absent</MenuItem>
              <MenuItem value="Leave">Leave</MenuItem>
              <MenuItem value="HalfDay">HalfDay</MenuItem>

            </Select>

          </FormControl>

        </DialogContent>

        <DialogActions>

          <Button onClick={handleClose}>
            Cancel
          </Button>

          <Button
            variant="contained"
            onClick={handleSave}
          >
            Save
          </Button>

        </DialogActions>

      </Dialog>

    </Paper>

  );

}