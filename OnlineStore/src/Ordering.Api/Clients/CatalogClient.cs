using System.Net;

namespace Ordering.Api.Clients
{
    // Only the fields this service needs from Store.Api's ProductResponse.
    public record CatalogProduct(long Id, string? Name, decimal UnitPrice, int AvailableQuantity);

    // Calls Store.Api (the catalog) over HTTP. The base address is set in Program.cs.
    public class CatalogClient(HttpClient http)
    {
        public async Task<CatalogProduct?> GetProduct(long id, CancellationToken ct)
        {
            var response = await http.GetAsync($"api/products/{id}", ct);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CatalogProduct>(ct);
        }
    }
}
