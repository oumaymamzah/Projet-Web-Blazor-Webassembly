using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeManagement.Models;

namespace BlazorApp_EmployeeList.services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetDepartments();
        Task<Department> GetDepartment(int id);
    }
}
