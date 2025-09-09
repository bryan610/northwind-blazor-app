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
    public class OrdersControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public OrdersControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAll_ReturnsOkAndList()
        {
            var response = await _client.GetAsync("/api/orders");
            response.EnsureSuccessStatusCode();
            var orders = await response.Content.ReadFromJsonAsync<List<OrderDto>>();
            Assert.NotNull(orders);
            Assert.True(orders.Count > 0, "Expected at least one order row returned.");
        }

        [Fact]
        public async Task GetById_ReturnsOkOrNotFound()
        {
            var response = await _client.GetAsync("/api/orders/10248");
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NotFound);
        }
    }
}
