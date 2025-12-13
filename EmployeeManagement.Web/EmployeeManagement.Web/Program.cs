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

// Remplace le port par celui de ton Web API
builder.Services.AddHttpClient<IEmployeeService, EmployeeService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7065/");
});

builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7065/");
});

// AutoMapper
builder.Services.AddAutoMapper(typeof(EmployeeProfile));

await builder.Build().RunAsync();
