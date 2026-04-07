using CarRent.Domain.Factories;
using CarRent.Infrastructure.Database;
using CarRent.Services;
using CarRent.Web.Mappings;
using Microsoft.AspNetCore.Mvc;

namespace CarRent.Web;

public static class DependencyInjection
{
    public static void AddApplication(this WebApplication app)
    {
        app.MapPost("/rent", async (IAppDbContext context, IRentFactory rentFactory, IValidateDatesService validateDatesService, [FromBody] RentDto request, CancellationToken cancellationToken) =>
        {
            try
            {
                validateDatesService.IsValid(request.StartDate, request.EndDate);
            }
            catch (InvalidDateRangeException)
            {
                return Results.BadRequest("Invalid dates");
            }

            var rents = context.Rents.Where(r => r.CarId == request.CarId).ToList();

            if (!validateDatesService.CanCarBeRented(rents, request.StartDate, request.EndDate))
            {
                return Results.BadRequest("Car is not available");
            }

            var rent = rentFactory.CreateRent(request.CarId, request.UserId, request.StartDate, request.EndDate);

            context.Rents.Add(rent);

            await context.SaveChangesAsync(cancellationToken);

            return Results.Ok(rent.ToDto());
        });
    }
}