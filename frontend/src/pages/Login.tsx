import { useState } from "react";
import {
  TextField,
  Button,
  Paper,
  Typography,
  Container,
  Box
} from "@mui/material";
import { useNavigate } from "react-router-dom";
import { loginUser } from "../services/authService";

export default function Login() {

  const navigate = useNavigate();

  const [email,setEmail] = useState("");
  const [password,setPassword] = useState("");
  const [loading,setLoading] = useState(false);

  const handleLogin = async () => {

    try{

      setLoading(true);

      const res = await loginUser(email,password);

      const token = res.data.token;

      localStorage.setItem("token",token);

      navigate("/dashboard");

    }
    catch{

      alert("Invalid email or password");

    }
    finally{

      setLoading(false);

    }

  };

  return (

    <Box
      sx={{
        minHeight:"100vh",
        display:"flex",
        alignItems:"center",
        justifyContent:"center",
        background:"linear-gradient(135deg,#1e3c72,#2a5298)"
      }}
    >

      <Container maxWidth="sm">

        <Paper
          elevation={10}
          sx={{
            padding:5,
            borderRadius:4,
            textAlign:"center"
          }}
        >

          <Typography variant="h4" fontWeight="bold" gutterBottom>

            Employee Management

          </Typography>

          <Typography variant="body1" color="text.secondary" gutterBottom>

            Login to your account

          </Typography>

          <TextField
            label="Email"
            fullWidth
            margin="normal"
            onChange={(e)=>setEmail(e.target.value)}
          />

          <TextField
            label="Password"
            type="password"
            fullWidth
            margin="normal"
            onChange={(e)=>setPassword(e.target.value)}
          />

          <Button
            variant="contained"
            fullWidth
            size="large"
            sx={{
              marginTop:3,
              borderRadius:2,
              padding:1.2
            }}
            onClick={handleLogin}
            disabled={loading}
          >

            {loading ? "Logging in..." : "Login"}

          </Button>

        </Paper>

      </Container>

    </Box>

  );

}