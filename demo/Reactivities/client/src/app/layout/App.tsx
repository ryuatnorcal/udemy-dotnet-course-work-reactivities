import { useState } from "react";
import { Box, Container, CssBaseline} from '@mui/material'
import { NavBar } from "./NavBar";
import { ActivityDashboard } from "../../features/activities/dashboard/ActivityDashboard";
import { useActivities } from "../../lib/hooks/userActivities";
function App() {
  
  const [selectedActivity, setSelectedActivity] = useState<Activity | undefined>(undefined);
  const [editMode, setEditMode] = useState(false);
  const {activities, isPending} = useActivities();
 
  const handleSelectActivity = (id: string) => {
    setSelectedActivity(activities?.find(x=> x.id === id ));
    setEditMode(false);
  }

  const handeCancelSelectActivity = () => setSelectedActivity(undefined);

  const handleOpenForm = (id?: string) => {
    if(id) handleSelectActivity(id);
    else handeCancelSelectActivity();
    setEditMode(true);
  }
  const handleFormClose = () => setEditMode(false);

  // const handleSubmitForm = (activity: Activity) => {
   
  //   setEditMode(false);
  // }


  return (
    <Box sx={{bgcolor: '#eeeeee', minHeight: '100vh'}}>
      <CssBaseline />
      <NavBar openForm={handleOpenForm} />
      <Container maxWidth="xl" sx={{mt:3}}>
        {!activities || isPending ? (
          <h3>...</h3>
      ):(
        <ActivityDashboard 
          activities={activities}
          selectActivity={handleSelectActivity}
          cancelActivity={handeCancelSelectActivity}  
          selectedActivity={selectedActivity}
          editMode={editMode}
          openForm={handleOpenForm}
          closeForm={handleFormClose}
        />
        )}
      </Container> 
      
    </Box>
  )
}

export default App
