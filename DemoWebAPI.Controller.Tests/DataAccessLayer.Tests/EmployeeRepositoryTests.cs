using FluentAssertions;
using Moq;
using System.Threading.Tasks;
using WebAPI.DataAccessLayer.Entities;
using WebAPI.DataAccessLayer.Helper;
using WebAPI.DataAccessLayer.Repositories;
using Xunit;

namespace DemoWebAPI.Tests.DataAccessLayer.Tests
{
    public class EmployeeRepositoryTests
    {
        private readonly Mock<IDbHelper> _dbHelperMock;
        private readonly EmployeeRepository _repository;

        public EmployeeRepositoryTests()
        {
            _dbHelperMock = new Mock<IDbHelper>();
            _repository = new EmployeeRepository(_dbHelperMock.Object);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ValidEmployee_ReturnsSuccessMessage()
        {
            // Arrange
            var employee = new Employee
            {
                EmployeeId = 41,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@test.com",
                Phone = null, // testing DBNull.Value case
                Department = "IT",
                JobTitle = "Developer",
                Salary = 80000,
                DateOfBirth = null, // testing DBNull.Value case
                IsActive = true
            };

            _dbHelperMock
                .Setup(x => x.ExecuteScalarAsync<string>(
                    "dbo.sp_Employee_Update",
                    It.IsAny<object>()))
                .ReturnsAsync("Success");

            // Act
            var result = await _repository.UpdateEmployeeAsync(employee);

            // Assert
            result.Should().Be("Employee updated successfully");

        }
    }
}