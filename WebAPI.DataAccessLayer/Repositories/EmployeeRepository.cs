using WebAPI.DataAccessLayer.Entities;
using WebAPI.DataAccessLayer.Helper;
using WebAPI.DataAccessLayer.Interfaces;

namespace WebAPI.DataAccessLayer.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDbHelper _dbHelper;

        public EmployeeRepository(IDbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<int> AddEmployeeAsync(Employee employee)
        {
            var parameters = new
            {                               
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = (object?)employee.Phone ?? DBNull.Value,
                Department = employee.Department,
                JobTitle = employee.JobTitle,
                Salary = employee.Salary,
                DateOfBirth = (object?)employee.DateOfBirth ?? DBNull.Value
            };

            return await _dbHelper.ExecuteScalarAsync<int>("dbo.sp_Employee_Insert", parameters);
        }

        public async Task<string> UpdateEmployeeAsync(Employee employee)
        {
            var parameters = new
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone= (object?)employee.Phone ?? DBNull.Value,
                Department= employee.Department,
                JobTitle= employee.JobTitle,
                Salary= employee.Salary,
                DateOfBirth= (object?)employee.DateOfBirth ?? DBNull.Value,
                IsActive= employee.IsActive
            };

            await _dbHelper.ExecuteScalarAsync<string>("dbo.sp_Employee_Update", parameters);
            return "Employee updated successfully";
        }

        public async Task<string> DeleteEmployeeAsync(int employeeId)
        {
            var parameters = new
            {
                EmployeeId = employeeId
            };

            await _dbHelper.ExecuteScalarAsync<string>("dbo.sp_Employee_Delete", parameters);
            return "Employee deleted successfully";
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int employeeId)
        {
            var parameters = new { EmployeeId = employeeId };

            return await _dbHelper.QuerySingleAsync<Employee>("dbo.sp_Employee_GetById", parameters);
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _dbHelper.QueryListAsync<Employee>("dbo.sp_Employee_GetAll");
        }
    }
}
