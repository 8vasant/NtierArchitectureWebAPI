using WebAPI.DataAccessLayer.Entities;

namespace WebAPI.DataAccessLayer.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<int> AddEmployeeAsync(Employee employee);
        Task<string> UpdateEmployeeAsync(Employee employee);
        Task<string> DeleteEmployeeAsync(int employeeId);
        Task<Employee?> GetEmployeeByIdAsync(int employeeId);
        Task<List<Employee>> GetAllEmployeesAsync();
    }
}
