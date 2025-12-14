using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;
using BlazorApp_EmployeeList.services;

namespace EmployeeManagement.Web.Pages
{
    public class EmployeeListBase : ComponentBase
    {
        [Inject] public IEmployeeService EmployeeService { get; set; }

        public List<Employee> Employees { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            var list = await EmployeeService.GetEmployees();
            Employees = list?.ToList() ?? new List<Employee>();
        }
    }
}
