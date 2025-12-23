using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.BusinessLogicLayer.Interfaces;
using WebAPI.DataAccessLayer.Entities;

namespace WebAPI.Controllers
{
 //   [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        /// <summary>
        /// Retrieves all active employees.
        /// </summary>
        /// <returns>List of employees</returns>
        [HttpGet("GetAllEmployee")]
        public async Task<IActionResult> GetAllEmployee()
        {
            var employeeList = await _employeeService.GetAllEmployeesAsync();
            return Ok(employeeList);
        }
        [HttpGet("GetEmployeeByID/{Id}")]
        public async Task<IActionResult> GetEmployeeByID(int Id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(Id);
            return Ok(employee);
        }
        [HttpPut("UpdateEmployee")]
        public async Task<IActionResult> UpdateEmployee(Employee employee)
        {
            var messaage = await _employeeService.UpdateEmployeeAsync(employee);
            return Ok(messaage);
        }
        [HttpPost("InsertEmployee")]
        public async Task<IActionResult> InsertEmployee(Employee employee)
        {
            var Id = await _employeeService.AddEmployeeAsync(employee);
            return Ok("Employee ID : "+ Id);
        }
        [HttpDelete("DeleteEmployee/{EmployeeId}")]
        public async Task<IActionResult> DeleteEmployee(int EmployeeId)
        {
            var message = await _employeeService.DeleteEmployeeAsync(EmployeeId);
            return Ok(message);
        }

    }
}
