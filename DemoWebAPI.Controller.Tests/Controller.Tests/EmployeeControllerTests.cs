using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.BusinessLogicLayer.Interfaces;
using WebAPI.Controllers;
using WebAPI.DataAccessLayer.Entities;
using Xunit;

namespace DemoWebAPI.Tests.Controller.Tests
{
    public class EmployeeControllerTests
    {

        private readonly Mock<IEmployeeService> _employeeServiceMock;
        private readonly EmployeeController _controller;

        public EmployeeControllerTests()
        {
            _employeeServiceMock = new Mock<IEmployeeService>();
            _controller = new EmployeeController(_employeeServiceMock.Object);
        }

        [Fact]
        public async Task GetAllEmployee_ReturnsOkWithList()
        {
            // Arrange
            var employees = new List<Employee>
            {
                CreateSampleEmployee(1),
                CreateSampleEmployee(2)
            };

            _employeeServiceMock
                .Setup(s => s.GetAllEmployeesAsync())
                .ReturnsAsync(employees);

            // Act
            var result = await _controller.GetAllEmployee();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<List<Employee>>(ok.Value);
            Assert.Equal(2, value.Count);
            _employeeServiceMock.Verify(s => s.GetAllEmployeesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetEmployeeByID_ReturnsOkWithEmployee()
        {
            // Arrange
            var employee = CreateSampleEmployee(10);
            _employeeServiceMock
                .Setup(s => s.GetEmployeeByIdAsync(10))
                .ReturnsAsync(employee);

            // Act
            var result = await _controller.GetEmployeeByID(10);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<Employee>(ok.Value);
            Assert.Equal(10, value.EmployeeId);
            _employeeServiceMock.Verify(s => s.GetEmployeeByIdAsync(10), Times.Once);
        }

        [Fact]
        public async Task InsertEmployee_ReturnsOkWithCreatedIdMessage()
        {
            // Arrange
            var employee = CreateSampleEmployee(0);
            _employeeServiceMock
                .Setup(s => s.AddEmployeeAsync(employee))
                .ReturnsAsync(123);

            // Act
            var result = await _controller.InsertEmployee(employee);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Employee ID : 123", ok.Value);
            _employeeServiceMock.Verify(s => s.AddEmployeeAsync(employee), Times.Once);
        }

        [Fact]
        public async Task UpdateEmployee_ReturnsOkWithMessage()
        {
            // Arrange
            var employee = CreateSampleEmployee(5);
            _employeeServiceMock
                .Setup(s => s.UpdateEmployeeAsync(employee))
                .ReturnsAsync("Updated");

            // Act
            var result = await _controller.UpdateEmployee(employee);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Updated", ok.Value);
            _employeeServiceMock.Verify(s => s.UpdateEmployeeAsync(employee), Times.Once);
        }

        [Fact]
        public async Task DeleteEmployee_ReturnsOkWithMessage()
        {
            // Arrange
            _employeeServiceMock
                .Setup(s => s.DeleteEmployeeAsync(7))
                .ReturnsAsync("Deleted");

            // Act
            var result = await _controller.DeleteEmployee(7);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Deleted", ok.Value);
            _employeeServiceMock.Verify(s => s.DeleteEmployeeAsync(7), Times.Once);
        }

        // Optional: ensure controller surfaces exceptions from service
        [Fact]
        public async Task GetEmployeeByID_WhenServiceThrows_ExceptionPropagates()
        {
            // Arrange
            _employeeServiceMock
                .Setup(s => s.GetEmployeeByIdAsync(It.IsAny<int>()))
                .ThrowsAsync(new InvalidOperationException("repo failure"));

            // Act / Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.GetEmployeeByID(1));
            _employeeServiceMock.Verify(s => s.GetEmployeeByIdAsync(1), Times.Once);
        }

        private static Employee CreateSampleEmployee(int id)
        {
            return new Employee
            {
                EmployeeId = id,
                FirstName = "Test",
                LastName = "User",
                Email = "test.user@example.com",
                Department = "Dev",
                JobTitle = "Engineer",
                Salary = 60000,
                HireDate = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
        }

    }
}
