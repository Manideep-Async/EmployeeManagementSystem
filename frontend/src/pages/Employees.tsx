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

import {
  getEmployees,
  createEmployee,
  updateEmployee,
  deleteEmployee
} from "../services/employeeService";

import { getDepartments } from "../services/departmentService";

export default function Employees() {

  const [employees, setEmployees] = useState<any[]>([]);
  const [departments, setDepartments] = useState<any[]>([]);
  const [search, setSearch] = useState("");

  const [open, setOpen] = useState(false);
  const [editingId, setEditingId] = useState<number | null>(null);

  const [formData, setFormData] = useState<any>({
    firstName: "",
    lastName: "",
    email: "",
    phone: "",
    departmentId: "",
    designation: "",
    salary: ""
  });

  useEffect(() => {

    loadEmployees();
    loadDepartments();

  }, []);

  const loadEmployees = async () => {

    const res = await getEmployees();

    setEmployees(res.data);

  };

  const loadDepartments = async () => {

    const res = await getDepartments();

    setDepartments(res.data);

  };

  const handleOpen = () => {

    setEditingId(null);

    setFormData({
      firstName: "",
      lastName: "",
      email: "",
      phone: "",
      departmentId: "",
      designation: "",
      salary: ""
    });

    setOpen(true);

  };

  const handleClose = () => {

    setOpen(false);

  };

  const handleChange = (e:any) => {

    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });

  };

  const handleSave = async () => {

    if(editingId){

      await updateEmployee(editingId, formData);

    }else{

      await createEmployee(formData);

    }

    handleClose();

    loadEmployees();

  };

  const handleEdit = (emp:any) => {

    setEditingId(emp.employeeId);

    setFormData({
      firstName: emp.firstName,
      lastName: emp.lastName,
      email: emp.email,
      phone: emp.phone,
      departmentId: emp.departmentId,
      designation: emp.designation,
      salary: emp.salary
    });

    setOpen(true);

  };

  const handleDelete = async (id:number) => {

    if(!window.confirm("Delete this employee?")) return;

    await deleteEmployee(id);

    loadEmployees();

  };

  const filteredEmployees = employees.filter((emp) =>
    emp.firstName?.toLowerCase().includes(search.toLowerCase()) ||
    emp.lastName?.toLowerCase().includes(search.toLowerCase()) ||
    emp.email?.toLowerCase().includes(search.toLowerCase())
  );

  return (

    <Paper sx={{ padding:3 }}>

      <Typography variant="h5" sx={{ marginBottom:2 }}>
        Employees
      </Typography>

      <Stack direction="row" spacing={2} sx={{ marginBottom:2 }}>

        <TextField
          label="Search Employee"
          size="small"
          value={search}
          onChange={(e)=>setSearch(e.target.value)}
        />

        <Button
          variant="contained"
          onClick={handleOpen}
        >
          Add Employee
        </Button>

      </Stack>

      <Table>

        <TableHead>

          <TableRow>
            <TableCell>ID</TableCell>
            <TableCell>Name</TableCell>
            <TableCell>Email</TableCell>
            <TableCell>Phone</TableCell>
            <TableCell>Department</TableCell>
            <TableCell>Designation</TableCell>
            <TableCell>Salary</TableCell>
            <TableCell>Actions</TableCell>
          </TableRow>

        </TableHead>

        <TableBody>

          {filteredEmployees.map((emp)=>{

            const dept = departments.find(
              d => d.departmentId === emp.departmentId
            );

            return(

              <TableRow key={emp.employeeId}>

                <TableCell>{emp.employeeId}</TableCell>

                <TableCell>
                  {emp.firstName} {emp.lastName}
                </TableCell>

                <TableCell>{emp.email}</TableCell>

                <TableCell>{emp.phone}</TableCell>

                <TableCell>
                  {dept ? dept.departmentName : ""}
                </TableCell>

                <TableCell>{emp.designation}</TableCell>

                <TableCell>{emp.salary}</TableCell>

                <TableCell>

                  <Button
                    size="small"
                    variant="outlined"
                    onClick={()=>handleEdit(emp)}
                  >
                    Edit
                  </Button>

                  <Button
                    size="small"
                    color="error"
                    variant="outlined"
                    sx={{ marginLeft:1 }}
                    onClick={()=>handleDelete(emp.employeeId)}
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

          {editingId ? "Edit Employee" : "Add Employee"}

        </DialogTitle>

        <DialogContent>

          <TextField
            label="First Name"
            name="firstName"
            fullWidth
            margin="normal"
            value={formData.firstName}
            onChange={handleChange}
          />

          <TextField
            label="Last Name"
            name="lastName"
            fullWidth
            margin="normal"
            value={formData.lastName}
            onChange={handleChange}
          />

          <TextField
            label="Email"
            name="email"
            fullWidth
            margin="normal"
            value={formData.email}
            onChange={handleChange}
          />

          <TextField
            label="Phone"
            name="phone"
            fullWidth
            margin="normal"
            value={formData.phone}
            onChange={handleChange}
          />

          <FormControl fullWidth margin="normal">

            <InputLabel>Department</InputLabel>

            <Select
              name="departmentId"
              value={formData.departmentId}
              onChange={handleChange}
            >

              {departments.map((dept)=>(
                <MenuItem
                  key={dept.departmentId}
                  value={dept.departmentId}
                >
                  {dept.departmentName}
                </MenuItem>
              ))}

            </Select>

          </FormControl>

          <TextField
            label="Designation"
            name="designation"
            fullWidth
            margin="normal"
            value={formData.designation}
            onChange={handleChange}
          />

          <TextField
            label="Salary"
            name="salary"
            fullWidth
            margin="normal"
            value={formData.salary}
            onChange={handleChange}
          />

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