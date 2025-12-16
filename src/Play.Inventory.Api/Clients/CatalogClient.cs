using Play.Common.Repositories.Responses;

namespace Play.Inventory.Api.Clients
{
    public class CatalogClient
    {
        private readonly HttpClient _httpClient;

        private const string _catalogRoute = "/api/Itens";


        public CatalogClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PaginatedResponse<CatalogItemDto>?> GetCatalogItensAsync()
        {
            var itens = await _httpClient.GetFromJsonAsync<PaginatedResponse<CatalogItemDto>>(_catalogRoute);

            return itens;
        }
    }
}