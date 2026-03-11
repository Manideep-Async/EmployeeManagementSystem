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
  Stack
} from "@mui/material";

import {
  getDepartments,
  createDepartment,
  updateDepartment,
  deleteDepartment
} from "../services/departmentService";

export default function Departments(){

  const [departments,setDepartments] = useState<any[]>([]);
  const [open,setOpen] = useState(false);
  const [editingId,setEditingId] = useState<number | null>(null);

  const [formData,setFormData] = useState<any>({
    departmentName:"",
    description:""
  });

  useEffect(()=>{
    loadDepartments();
  },[]);

  const loadDepartments = async()=>{

    const res = await getDepartments();

    setDepartments(res.data);

  };

  const handleOpen = ()=>{

    setEditingId(null);

    setFormData({
      departmentName:"",
      description:""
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

  const handleSave = async()=>{

    if(editingId){

      await updateDepartment(editingId,formData);

    }else{

      await createDepartment(formData);

    }

    handleClose();

    loadDepartments();

  };

  const handleEdit = (dept:any)=>{

    setEditingId(dept.departmentId);

    setFormData({
      departmentName:dept.departmentName,
      description:dept.description
    });

    setOpen(true);

  };

  const handleDelete = async(id:number)=>{

    if(!window.confirm("Delete department?")) return;

    await deleteDepartment(id);

    loadDepartments();

  };

  return(

    <Paper sx={{padding:3}}>

      <Typography variant="h5" sx={{marginBottom:2}}>
        Departments
      </Typography>

      <Stack direction="row" sx={{marginBottom:2}}>

        <Button
          variant="contained"
          onClick={handleOpen}
        >
          Add Department
        </Button>

      </Stack>

      <Table>

        <TableHead>

          <TableRow>
            <TableCell>ID</TableCell>
            <TableCell>Name</TableCell>
            <TableCell>Description</TableCell>
            <TableCell>Actions</TableCell>
          </TableRow>

        </TableHead>

        <TableBody>

          {departments.map((dept)=>(
            
            <TableRow key={dept.departmentId}>

              <TableCell>{dept.departmentId}</TableCell>

              <TableCell>{dept.departmentName}</TableCell>

              <TableCell>{dept.description}</TableCell>

              <TableCell>

                <Button
                  size="small"
                  variant="outlined"
                  onClick={()=>handleEdit(dept)}
                >
                  Edit
                </Button>

                <Button
                  size="small"
                  color="error"
                  variant="outlined"
                  sx={{marginLeft:1}}
                  onClick={()=>handleDelete(dept.departmentId)}
                >
                  Delete
                </Button>

              </TableCell>

            </TableRow>

          ))}

        </TableBody>

      </Table>


      <Dialog open={open} onClose={handleClose}>

        <DialogTitle>

          {editingId ? "Edit Department" : "Add Department"}

        </DialogTitle>

        <DialogContent>

          <TextField
            label="Department Name"
            name="departmentName"
            fullWidth
            margin="normal"
            value={formData.departmentName}
            onChange={handleChange}
          />

          <TextField
            label="Description"
            name="description"
            fullWidth
            margin="normal"
            value={formData.description}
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