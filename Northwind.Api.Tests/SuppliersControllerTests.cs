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
    public class SuppliersControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public SuppliersControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAll_ReturnsOkAndList()
        {
            var response = await _client.GetAsync("/api/suppliers");
            response.EnsureSuccessStatusCode();
            var suppliers = await response.Content.ReadFromJsonAsync<List<SupplierDto>>();
            Assert.NotNull(suppliers);
            Assert.True(suppliers.Count > 0, "Expected at least one supplier row returned.");
        }

        [Fact]
        public async Task GetById_ReturnsOkOrNotFound()
        {
            var response = await _client.GetAsync("/api/suppliers/1");
            Assert.True(response.StatusCode == System.Net.HttpStatusCode.OK || response.StatusCode == System.Net.HttpStatusCode.NotFound);
        }
    }
}
