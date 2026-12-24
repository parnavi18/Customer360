using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Shared;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ServiceRequestServices.Data.ServiceCommunicationsDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ServiceCommunicationsDb")));
builder.Services.AddHealthChecks();
builder.Services.AddSmartSaveJwt(builder.Configuration);
var app = builder.Build();
using(var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ServiceRequestServices.Data.ServiceCommunicationsDb>();
    dbContext.Database.EnsureCreated();
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.MapScalarApiReference();
app.UseAuthentication();        
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
