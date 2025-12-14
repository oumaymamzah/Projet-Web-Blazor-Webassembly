using AutoMapper;
using BlazorApp_EmployeeList.services;
using EmployeeManagement.Models;
using EmployeeManagement.Web;
using EmployeeManagement.Web.Models;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7193/")
});

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(EmployeeProfile));

await builder.Build().RunAsync();
