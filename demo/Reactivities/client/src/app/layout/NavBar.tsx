import { Group } from '@mui/icons-material'
import { Box,Container, AppBar, Toolbar, Typography, Button } from '@mui/material'
type Props ={
    openForm: () => void
}
export const NavBar = ({openForm}:Props) => {
  return (
    <Box sx={{ flexGrow: 1 }}>
      <AppBar position="static" sx={{backgroundImage: 'linear-gradient(135deg, #182a73 0%, #218aae 69%, #20a7ac 89%)'}}>
        <Container maxWidth='xl'>
            <Toolbar sx={{display:'flex', justifyContent: 'space-between'}}>
                <Box>
                    <Box sx={{display: 'flex'}}>
                        <Group fontSize="large" />
                        <Typography variant="h4" sx={{fontWeight: 'bold'}}>Reactivities</Typography>
                    </Box>
                </Box>
                <Box sx={{display: 'flex'}}>
                    <Box sx={{fontSize: '1.2rem', textTransform: 'uppercase', fontWeight:'bold', padding: '1rem'}} >
                        Activities
                    </Box>
                    <Box sx={{fontSize: '1.2rem', textTransform: 'uppercase', fontWeight:'bold', padding: '1rem'}} >
                        About
                    </Box>
                    <Box sx={{fontSize: '1.2rem', textTransform: 'uppercase', fontWeight:'bold', padding: '1rem'}} >
                        Contact
                    </Box>
                </Box>
                <Button size='large' variant='contained' color='warning' onClick={() => openForm()}>Create activity</Button>
            </Toolbar>
        </Container>
      </AppBar>
    </Box>
  )
}
