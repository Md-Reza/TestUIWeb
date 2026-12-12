
using System.Net.Http.Json;
using WebTestProgram.Dto;
using WebTestProgram.ViewModel;

namespace WebTestProgram.Service
{
    public sealed class ItemService
    {
        private readonly HttpClient _httpClient;

        public ItemService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ItemViewModel>> GetAllItemsAsync()
        {
            var response = await _httpClient.GetAsync("api/data/items");

            if (!response.IsSuccessStatusCode)
                return new List<ItemViewModel>();

            return await response.Content
                .ReadFromJsonAsync<List<ItemViewModel>>()
                ?? new List<ItemViewModel>();
        }

        public async Task<bool> DeleteItemAsync(long itemId)
        {
            var response = await _httpClient.DeleteAsync(
                $"api/data/items/{itemId}");

            return response.IsSuccessStatusCode;
        }

        public async Task<IResponseViewModel> SaveItemAsync(ItemDto itemDto)
        {
            var res = await _httpClient.PostAsJsonAsync($"api/data/Saveitem", itemDto);
            var result = await res.Content.ReadFromJsonAsync<IResponseViewModel>();
            return result;
        }
    }
}
