using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;
using BlazorApp_EmployeeList.services;

namespace BlazorApp_EmployeeList.Pages
{
    public class DeleteEmployeeBase : ComponentBase
    {
        [Inject] public IEmployeeService EmployeeService { get; set; }
        [Inject] public IDepartmentService DepartmentService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }

        [Parameter] public int Id { get; set; }

        public Employee Employee { get; set; }
        public List<Department> Departments { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            Employee = await EmployeeService.GetEmployee(Id);
            Departments = (await DepartmentService.GetDepartments()).ToList();
        }

        protected async Task Delete_Click()
        {
            await EmployeeService.DeleteEmployee(Employee.EmployeeId);
            NavigationManager.NavigateTo("/EmployeeList");
        }
    }
}
