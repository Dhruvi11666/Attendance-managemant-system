using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using AttendanceSystem.Data;
using AttendanceSystem.Models;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AttendanceSystem.Services.ICurrentUserService, AttendanceSystem.Services.CurrentUserService>();
builder.Services.AddScoped<AttendanceSystem.Services.ISalaryCalculationService, AttendanceSystem.Services.SalaryCalculationService>();
builder.Services.AddScoped<AttendanceSystem.Services.IAttendanceService, AttendanceSystem.Services.AttendanceService>();
builder.Services.AddScoped<AttendanceSystem.Services.IEnsureEmployeeService, AttendanceSystem.Services.EnsureEmployeeService>();
builder.Services.AddScoped<AttendanceSystem.Services.IReportPdfService, AttendanceSystem.Services.ReportPdfService>();
// In development, no real email is sent; password reset link is shown at /Home/ResetLink instead
if (builder.Environment.IsDevelopment())
    builder.Services.AddSingleton<IEmailSender, AttendanceSystem.Services.DevelopmentEmailSender>();
else
    builder.Services.AddSingleton<IEmailSender, AttendanceSystem.Services.NoOpEmailSender>();

var app = builder.Build();

await AttendanceSystem.Data.DbSeeder.SeedAsync(app.Services);
await AttendanceSystem.Data.DbSeeder.EnsureCurrentMonthPayrollAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
