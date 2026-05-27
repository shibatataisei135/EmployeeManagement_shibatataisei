using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Web.Infrastructures;
using EmployeeManagement.Web.Infrastructures.Repositories;
using EmployeeManagement.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<EmpRepository>();
builder.Services.AddScoped<DeptRepository>();
builder.Services.AddScoped<EmpService>();
builder.Services.AddScoped<LoginRepository>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<DeptService>();
builder.Services.AddDbContext<EmployeeManagementDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.UseStaticFiles();

app.UseRouting();


app.Run();