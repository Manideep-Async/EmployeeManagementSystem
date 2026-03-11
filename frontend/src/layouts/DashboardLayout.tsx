import { Box } from "@mui/material";
import Sidebar from "../components/Sidebar";
import Topbar from "../components/Topbar";

export default function DashboardLayout({children}: any){

  return(

    <Box sx={{display:"flex"}}>

      <Sidebar/>

      <Box sx={{flexGrow:1}}>

        <Topbar/>

        <Box sx={{padding:3}}>

          {children}

        </Box>

      </Box>

    </Box>

  );

}