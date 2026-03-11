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
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Select,
  MenuItem,
  FormControl,
  InputLabel
} from "@mui/material";

import { getSalaryPayments, addSalaryPayment } from "../services/salaryService";
import { getEmployees } from "../services/employeeService";

export default function Salary(){

  const [payments,setPayments] = useState<any[]>([]);
  const [employees,setEmployees] = useState<any[]>([]);
  const [open,setOpen] = useState(false);

  const [formData,setFormData] = useState<any>({
    employeeId:"",
    paymentMonth:"",
    paymentYear:"",
    basicSalary:"",
    bonus:"",
    deductions:"",
    netSalary:"",
    paymentDate:""
  });

  useEffect(()=>{
    loadPayments();
    loadEmployees();
  },[]);

  const loadPayments = async()=>{
    const res = await getSalaryPayments();
    setPayments(res);
  };

  const loadEmployees = async()=>{
    const res = await getEmployees();
    setEmployees(res.data);
  };

  const handleChange = (e:any)=>{
    setFormData({
      ...formData,
      [e.target.name]:e.target.value
    });
  };

  const handleSave = async () => {

  const payload = {
    employeeId: Number(formData.employeeId),
    paymentMonth: Number(formData.paymentMonth),
    paymentYear: Number(formData.paymentYear),
    basicSalary: Number(formData.basicSalary),
    bonus: Number(formData.bonus),
    deductions: Number(formData.deductions),
    netSalary: Number(formData.netSalary),
    paymentDate: formData.paymentDate
  };

  await addSalaryPayment(payload);

  setOpen(false);

  loadPayments();
};

  return(

    <Paper sx={{padding:3}}>

      <Typography variant="h5" sx={{marginBottom:2}}>
        Salary Payments
      </Typography>

      <Button
        variant="contained"
        sx={{marginBottom:2}}
        onClick={()=>setOpen(true)}
      >
        Add Salary Payment
      </Button>

      <Table>

        <TableHead>
          <TableRow>
            <TableCell>ID</TableCell>
            <TableCell>Employee</TableCell>
            <TableCell>Month</TableCell>
            <TableCell>Year</TableCell>
            <TableCell>Net Salary</TableCell>
            <TableCell>Payment Date</TableCell>
          </TableRow>
        </TableHead>

        <TableBody>

          {payments.map((pay)=>{

            const emp = employees.find(
              e => e.employeeId === pay.employeeId
            );

            return(

              <TableRow key={pay.paymentId}>

                <TableCell>{pay.paymentId}</TableCell>

                <TableCell>
                  {emp ? emp.firstName + " " + emp.lastName : ""}
                </TableCell>

                <TableCell>{pay.paymentMonth}</TableCell>

                <TableCell>{pay.paymentYear}</TableCell>

                <TableCell>{pay.netSalary}</TableCell>

                <TableCell>{pay.paymentDate}</TableCell>

              </TableRow>

            )

          })}

        </TableBody>

      </Table>


      <Dialog open={open} onClose={()=>setOpen(false)}>

        <DialogTitle>Add Salary Payment</DialogTitle>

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
            label="Month"
            name="paymentMonth"
            fullWidth
            margin="normal"
            onChange={handleChange}
          />

          <TextField
            label="Year"
            name="paymentYear"
            fullWidth
            margin="normal"
            onChange={handleChange}
          />

          <TextField
            label="Basic Salary"
            name="basicSalary"
            fullWidth
            margin="normal"
            onChange={handleChange}
          />

          <TextField
            label="Bonus"
            name="bonus"
            fullWidth
            margin="normal"
            onChange={handleChange}
          />

          <TextField
            label="Deductions"
            name="deductions"
            fullWidth
            margin="normal"
            onChange={handleChange}
          />

          <TextField
            label="Net Salary"
            name="netSalary"
            fullWidth
            margin="normal"
            onChange={handleChange}
          />

          <TextField
            type="date"
            name="paymentDate"
            fullWidth
            margin="normal"
            onChange={handleChange}
          />

        </DialogContent>

        <DialogActions>

          <Button onClick={()=>setOpen(false)}>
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