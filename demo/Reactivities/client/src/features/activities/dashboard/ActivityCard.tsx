import { Box, Button, Card, CardContent, Chip, Typography } from "@mui/material"
import { useActivities } from "../../../lib/hooks/userActivities"

type Props = {
    activity: Activity
    selectActivity: (id: string) => void
    
}
export const ActivityCard = ({activity, selectActivity}: Props) => {

    const {deleteActivity} = useActivities()

  return (
    <Card sx={{boarderRadius: 3}}>
        <CardContent>
            <Typography variant="h5">{activity.title}</Typography>
            <Typography sx={{color: 'text.secondary',md: 1}}>{activity.date}</Typography>
            <Typography variant="body2" sx={{md: 1}}>{activity.description}</Typography>
            <Typography variant="subtitle1" sx={{md: 1}}>{activity.city}</Typography>
        </CardContent>
        <CardContent sx={{display:'flex', justifyContent: 'space-between', pb: 2}}>
            <Chip label={activity.category} variant="outlined" />
            <Box>
                <Button size="medium" variant="contained" onClick={() => selectActivity(activity.id)}>View</Button>
                <Button size="medium" variant="contained" color="error" disabled={deleteActivity.isPending} onClick={() => deleteActivity.mutate(activity.id)}>Delete</Button>
            </Box>
        </CardContent>
    </Card>
  )
}
