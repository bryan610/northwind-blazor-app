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
    public class ShippersControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ShippersControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAll_ReturnsOkAndList()
        {
            var response = await _client.GetAsync("/api/shippers");
            response.EnsureSuccessStatusCode();
            var shippers = await response.Content.ReadFromJsonAsync<List<ShipperDto>>();
            Assert.NotNull(shippers);
            Assert.True(shippers.Count > 0, "Expected at least one shipper row returned.");
        }

        [Fact]
        public async Task GetById_ReturnsOkOrNotFound()
        {
            var response = await _client.GetAsync("/api/shippers/1");
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NotFound);
        }
    }
}
