using Xunit;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net.Http.Json;
using System.Net;
using System.Collections.Generic;
using Northwind.Api;
using Northwind.Api.Controllers;
using Northwind.Shared;

namespace Northwind.Api.Tests
{
    public class CategoriesControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public CategoriesControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetCategories_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/categories");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task CreateCategory_ReturnsCreated()
        {
            var dto = new CategoryDto { CategoryName = "TestCategory", Description = "TestDesc" };
            var response = await _client.PostAsJsonAsync("/api/categories", dto);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var created = await response.Content.ReadFromJsonAsync<CategoryDto>();
            Assert.NotNull(created);
            Assert.Equal("TestCategory", created.CategoryName);
        }

        [Fact]
        public async Task UpdateCategory_ReturnsNoContent()
        {
            // First create
            var dto = new CategoryDto { CategoryName = "ToUpdate", Description = "Desc" };
            var createResp = await _client.PostAsJsonAsync("/api/categories", dto);
            var created = await createResp.Content.ReadFromJsonAsync<CategoryDto>();
            // Update
            created.Description = "UpdatedDesc";
            var updateResp = await _client.PutAsJsonAsync($"/api/categories/{created.CategoryID}", created);
            Assert.Equal(HttpStatusCode.NoContent, updateResp.StatusCode);
        }

        [Fact]
        public async Task DeleteCategory_ReturnsNoContent()
        {
            // First create
            var dto = new CategoryDto { CategoryName = "ToDelete", Description = "Desc" };
            var createResp = await _client.PostAsJsonAsync("/api/categories", dto);
            var created = await createResp.Content.ReadFromJsonAsync<CategoryDto>();
            // Delete
            var deleteResp = await _client.DeleteAsync($"/api/categories/{created.CategoryID}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResp.StatusCode);
        }
    }
}
