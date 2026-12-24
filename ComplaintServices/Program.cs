using ComplaintServices.Data;
using ComplaintServices.Integrations;
using ComplaintServices.Middleware;
using ComplaintServices.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<ComplaintDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ComplaintDb")));

builder.Services.AddScoped<ComplaintWorkflowService>();
builder.Services.AddScoped<SlaCalculatorService>();

builder.Services.AddHttpClient<CustomerValidationClient>(client =>
{
    var baseUrl = builder.Configuration["Integrations:CustomerApiBaseUrl"];
    if (!string.IsNullOrWhiteSpace(baseUrl))
        client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddHttpClient<CommunicationLogClient>(client =>
{
    var baseUrl = builder.Configuration["Integrations:CommunicationApiBaseUrl"];
    if (!string.IsNullOrWhiteSpace(baseUrl))
        client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
