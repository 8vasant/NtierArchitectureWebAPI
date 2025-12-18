using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.DataAccessLayer.Entities;

namespace WebAPI.BusinessLogicLayer.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<int> AddEmployeeAsync(Employee employee);
        Task<string> UpdateEmployeeAsync(Employee employee);
        Task<string> DeleteEmployeeAsync(int employeeId);
        Task<Employee?> GetEmployeeByIdAsync(int employeeId);
    }
}
