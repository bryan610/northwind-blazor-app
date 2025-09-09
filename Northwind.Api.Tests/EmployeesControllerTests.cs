using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using Xunit;
using Northwind.Api;
using Northwind.Api.Controllers;

namespace Northwind.Api.Tests
{
    public class EmployeesControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public EmployeesControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAll_ReturnsOkAndList()
        {
            var response = await _client.GetAsync("/api/employees");
            response.EnsureSuccessStatusCode();
            var employees = await response.Content.ReadFromJsonAsync<List<EmployeesController.EmployeeDto>>();
            Assert.NotNull(employees);
            Assert.True(employees.Count > 0, "Expected at least one employee row returned.");
        }

        [Fact]
        public async Task GetById_ReturnsOkOrNotFound()
        {
            var response = await _client.GetAsync("/api/employees/1");
            Assert.True(response.StatusCode == System.Net.HttpStatusCode.OK || response.StatusCode == System.Net.HttpStatusCode.NotFound);
        }
    }
}
