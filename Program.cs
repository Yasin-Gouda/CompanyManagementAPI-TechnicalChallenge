using CompanyManagementAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CompanyDB")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:CompanyDB.");

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<CompanyContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();

app.Run();
