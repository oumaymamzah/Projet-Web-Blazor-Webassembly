using System.Threading.Tasks;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Components;
using BlazorApp_EmployeeList.services;

namespace BlazorApp_EmployeeList.Pages
{
    public class EmployeeDetailsBase : ComponentBase
    {
        [Inject] public IEmployeeService EmployeeService { get; set; }

        [Parameter] public int Id { get; set; }

        public Employee Employee { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Employee = await EmployeeService.GetEmployee(Id);
        }
    }
}
