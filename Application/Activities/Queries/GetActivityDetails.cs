using System;
using Domain;
using MediatR;
using Persistence;

namespace Application.Activities.Queries;

public class GetActivityDetails
{
    public class Query : IRequest<Activity>
    {
        public string Id { get; set; } = null!;
    }

    public class Handler(AppDbContext context) : IRequestHandler<Query, Activity>
    {

        public async Task<Activity> Handle(Query request, CancellationToken cancellationToken)
        {
            var activity = await context.Activities.FindAsync([ request.Id ], cancellationToken);

            return activity is null ? throw new Exception($"Activity with id {request.Id} not found") : activity;
        }
    }
}
