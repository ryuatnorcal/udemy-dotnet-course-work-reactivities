using System;
using MediatR;
using Domain;
using Persistence;
using AutoMapper;

namespace Application.Commands;

public class EditActivity
{
    public class Command : IRequest
    {
        public required Activity Activity { get; set; }
    }

    public class Handler(AppDbContext context, IMapper mapper) : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            var activity = await context.Activities.FindAsync([request.Activity.Id], cancellationToken) 
                ?? throw new Exception("Cannot find activity");

            //  Non Auto Mapper method: you can add manually for each attributes 
            // activity.Title = request.Activity.Title;

            // auto mapper way: Source, Destination
            mapper.Map(request.Activity, activity);

            await context.SaveChangesAsync(cancellationToken);

            // cancellationToken: In the event of user leave the page, cancellationToken can stop process. 
            
        }
    }
}
