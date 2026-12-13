
using System.Net.Http.Json;
using WebTestProgram.Dto;
using WebTestProgram.Pages;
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

        public async Task<IResponseViewModel> SaveItemAsync(ItemDto itemDto)
        {
            var res = await _httpClient.PostAsJsonAsync($"api/data/Saveitem", itemDto);
            var result = await res.Content.ReadFromJsonAsync<IResponseViewModel>();
            return result;
        }
        public async Task<IResponseViewModel> DeleteItemAsync(long itemId)
        {
            var res = await _httpClient.PostAsync($"api/data/DeleteItem/{itemId}",null);
            var result = await res.Content.ReadFromJsonAsync<IResponseViewModel>();
            return result;
        }
        public async Task<List<EmployeeViewModel>> EmployeesAsync()
        {
            var res = await _httpClient.GetAsync($"api/data/Employees");
            var result = await res.Content.ReadFromJsonAsync<List<EmployeeViewModel>>();
            return result;
        }
        public async Task<List<EmployeeSalaryRankViewModel>> TopSalaryRankAsync()
        {
            var res = await _httpClient.GetAsync($"api/data/TopSalaryRank");
            var result = await res.Content.ReadFromJsonAsync<List<EmployeeSalaryRankViewModel>>();
            return result;
        }
    }
}
