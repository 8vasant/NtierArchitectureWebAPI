using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.BusinessLogicLayer.Services;
using WebAPI.DataAccessLayer.Entities;
using WebAPI.DataAccessLayer.Interfaces;
using Xunit;

namespace DemoWebAPI.Tests.BusinessLogicLayer.Tests
{

    public class EmployeeServiceTests
    {
        private readonly EmployeeService _employeeService;
        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock;
        private readonly Mock<ILogger<EmployeeService>> _loggerMock;

        public EmployeeServiceTests()
        {
            _employeeRepositoryMock = new Mock<IEmployeeRepository>();
            _loggerMock = new Mock<ILogger<EmployeeService>>();
            _employeeService = new EmployeeService(_employeeRepositoryMock.Object, _loggerMock.Object);
        }
        [Fact]
        public async Task GetAllEmployeesAsync_ReturnsSuccessResults()
        { // Arrange
            var employees = new List<Employee>
        {
            new Employee
            {
                EmployeeId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@test.com",
                Department = "IT",
                JobTitle = "Developer",
                Salary = 80000,
                HireDate = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Employee
            {
                EmployeeId = 2,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@test.com",
                Department = "HR",
                JobTitle = "Manager",
                Salary = 90000,
                HireDate = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

            _employeeRepositoryMock
                .Setup(repo => repo.GetAllEmployeesAsync())
                .ReturnsAsync(employees);

            // Act
            var result = await _employeeService.GetAllEmployeesAsync();

            // Assert
            Assert.NotNull(result);
           var resultList = Assert.IsAssignableFrom<List<Employee>>(result);
            Assert.Equal(2, resultList.Count());

            _employeeRepositoryMock.Verify(
                repo => repo.GetAllEmployeesAsync(),
                Times.Once);
        }
    }
}

