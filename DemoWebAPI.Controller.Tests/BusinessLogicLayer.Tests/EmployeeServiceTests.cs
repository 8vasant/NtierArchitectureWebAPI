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
        {
            // Arrange
            var employees = CreateSampleEmployeeList();
            _employeeRepositoryMock
                .Setup(repo => repo.GetAllEmployeesAsync())
                .ReturnsAsync(employees);

            // Act
            var result = await _employeeService.GetAllEmployeesAsync();

            // Assert
            Assert.NotNull(result);
            var resultList = Assert.IsAssignableFrom<List<Employee>>(result);
            Assert.Equal(2, resultList.Count);

            _employeeRepositoryMock.Verify(repo => repo.GetAllEmployeesAsync(), Times.Once);
        }

        [Fact]
        public async Task AddEmployeeAsync_ReturnsEmployeeId()
        {
            // Arrange
            var employee = CreateSampleEmployee();
            _employeeRepositoryMock
                .Setup(repo => repo.AddEmployeeAsync(employee))
                .ReturnsAsync(123);

            // Act
            var result = await _employeeService.AddEmployeeAsync(employee);

            // Assert
            Assert.Equal(123, result);
            _employeeRepositoryMock.Verify(repo => repo.AddEmployeeAsync(employee), Times.Once);
        }


        [Fact]
        public async Task DeleteEmployeeAsync_ReturnsMessage()
        {
            // Arrange
            int id = 5;
            _employeeRepositoryMock
                .Setup(repo => repo.DeleteEmployeeAsync(id))
                .ReturnsAsync("Deleted");

            // Act
            var result = await _employeeService.DeleteEmployeeAsync(id);

            // Assert
            Assert.Equal("Deleted", result);
            _employeeRepositoryMock.Verify(repo => repo.DeleteEmployeeAsync(id), Times.Once);
        }

      
        [Fact]
        public async Task GetEmployeeByIdAsync_ReturnsEmployee()
        {
            // Arrange
            int id = 10;
            var employee = CreateSampleEmployee();
            employee.EmployeeId = id;

            _employeeRepositoryMock
                .Setup(repo => repo.GetEmployeeByIdAsync(id))
                .ReturnsAsync(employee);

            // Act
            var result = await _employeeService.GetEmployeeByIdAsync(id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(id, result!.EmployeeId);
            _employeeRepositoryMock.Verify(repo => repo.GetEmployeeByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetEmployeeByIdAsync_ReturnsNull_WhenNotFound()
        {
            // Arrange
            int id = 999;
            _employeeRepositoryMock
                .Setup(repo => repo.GetEmployeeByIdAsync(id))
                .ReturnsAsync((Employee?)null);

            // Act
            var result = await _employeeService.GetEmployeeByIdAsync(id);

            // Assert
            Assert.Null(result);
            _employeeRepositoryMock.Verify(repo => repo.GetEmployeeByIdAsync(id), Times.Once);
        }

       
        [Fact]
        public async Task UpdateEmployeeAsync_ReturnsMessage()
        {
            // Arrange
            var employee = CreateSampleEmployee();
            _employeeRepositoryMock
                .Setup(repo => repo.UpdateEmployeeAsync(employee))
                .ReturnsAsync("Updated");

            // Act
            var result = await _employeeService.UpdateEmployeeAsync(employee);

            // Assert
            Assert.Equal("Updated", result);
            _employeeRepositoryMock.Verify(repo => repo.UpdateEmployeeAsync(employee), Times.Once);
        }
       
        private static Employee CreateSampleEmployee()
        {
            return new Employee
            {
                EmployeeId = 0,
                FirstName = "Test",
                LastName = "User",
                Email = "test.user@test.com",
                Department = "QA",
                JobTitle = "Tester",
                Salary = 60000,
                HireDate = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
        }
        private static List<Employee> CreateSampleEmployeeList()
        {
            return new List<Employee>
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

        }
    }
}
