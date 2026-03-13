
using Hangfire;
using Hangfire.SqlServer;
using LicenseService.API.CORS.Handlers;
using LicenseService.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ApplyLicenseHandler>();
builder.Services.AddScoped<GetLicensesHandler>();
builder.Services.AddScoped<LicenseRenewalJob>();


builder.Services.AddHangfireServer();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



var app = builder.Build();
app.UseHangfireDashboard();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();

RecurringJob.AddOrUpdate<LicenseRenewalJob>(
    "license-renewal-job",
    job => job.CheckLicenseRenewal(),
    Cron.Daily);
