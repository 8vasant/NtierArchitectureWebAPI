using Microsoft.Extensions.Logging;
using WebAPI.BusinessLogicLayer.Interfaces;
using WebAPI.DataAccessLayer.Entities;
using WebAPI.DataAccessLayer.Interfaces;

namespace WebAPI.BusinessLogicLayer.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRespository;
        private readonly ILogger<EmployeeService> _logger;
        public EmployeeService(IEmployeeRepository employeeRespository, ILogger<EmployeeService> logger)
        {
            _employeeRespository = employeeRespository;
            _logger = logger;
        }
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            try
            {
                var employeesList = await _employeeRespository.GetAllEmployeesAsync();
                return employeesList;
            }
            catch (Exception ex)
            {
                _logger.LogInformation("GetAllEmployeesAsync service [Error Occured]:.." + ex);
                throw;
            }

        }

        public async Task<int> AddEmployeeAsync(Employee employee)
        {
            try
            {
                int employeeID = await _employeeRespository.AddEmployeeAsync(employee);
                return employeeID;
            }
            catch (Exception ex)
            {
                _logger.LogInformation("AddEmployeeAsync service [Error Occured]:.." + ex);
                throw;
            }

        }

        public async Task<string> DeleteEmployeeAsync(int employeeId)
        {
            try
            {
                string message = await _employeeRespository.DeleteEmployeeAsync(employeeId);
                return message;
            }
            catch (Exception ex)
            {
                _logger.LogInformation("DeleteEmployeeAsync service [Error Occured]:.." + ex);
                throw;
            }
        }

        public async  Task<Employee?> GetEmployeeByIdAsync(int employeeId)
        {
            try
            {
                var employee = await _employeeRespository.GetEmployeeByIdAsync(employeeId);              
                return employee;
            }
            catch (Exception ex)
            {
                _logger.LogInformation("GetEmployeeByIdAsync service [Error Occured]:.." + ex);
                throw;
            }
        }

        public async Task<string> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                string message = await _employeeRespository.UpdateEmployeeAsync(employee);
                return message;
            }
            catch (Exception ex)
            {
                _logger.LogInformation("UpdateEmployeeAsync service [Error Occured]:.." + ex);
                throw;
            }
        }
    }
}
