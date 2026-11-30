using System;
using Application.Activities.Queries;
using Application.Commands;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Persistence;

namespace API.Controllers;

// Classname(context ctx) // primary constructor: short cut way to instanciate constructor
public class ActivitiesController : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await Mediator.Send(new GetActivityList.Query());
    }
    [HttpGet("{id}")] // param with id
    public async Task<ActionResult<Activity>> GetActivities(string id)
    {
        // We moved to mediator under application 
        // var activity = await context.Activities.FindAsync(id);
        // if (activity == null) return NotFound();
        return await Mediator.Send(new GetActivityDetails.Query{Id = id });
    }

    [HttpPost]
    public async Task<ActionResult<string>> CreateActivity(Activity activity)
    {
        return await Mediator.Send(new CreateActivity.Command{Activity = activity});
    }

    [HttpPut]
    public async Task<ActionResult> EditActivity(Activity activity)
    {
        await Mediator.Send(new EditActivity.Command{Activity = activity});
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteActivity(string id)
    {
        await Mediator.Send(new DeleteActivity.Command{Id = id});
        return Ok();
    }
}
