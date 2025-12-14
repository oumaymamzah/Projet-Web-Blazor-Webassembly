using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;
using BlazorApp_EmployeeList.services;

namespace BlazorApp_EmployeeList.Pages
{
    public class CreateEmployeeBase : ComponentBase
    {
        [Inject] public IEmployeeService EmployeeService { get; set; }
        [Inject] public IDepartmentService DepartmentService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }

        public Employee Employee { get; set; } = new Employee();
        public List<Department> Departments { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            Departments = (await DepartmentService.GetDepartments()).ToList();

            Employee = new Employee
            {
                DepartmentId = Departments.FirstOrDefault()?.DepartmentId ?? 0,
                DateOfBrith = DateTime.Now,
                PhotoPath = "images/nophoto.png"
            };
        }

        protected async Task HandleValidSubmit()
        {
            var result = await EmployeeService.CreateEmployee(Employee);
            if (result != null)
            {
                NavigationManager.NavigateTo("/EmployeeList");
            }
        }
    }
}
