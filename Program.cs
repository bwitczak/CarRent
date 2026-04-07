using CarRent.Web;
using CarRent.Infrastructure;
using CarRent.Infrastructure.Database;
using CarRent.Services;
using CarRent.Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFactories();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddServices();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    await DatabaseInitializer.InitializeAsync(app.Services);
}

app.AddApplication();
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
