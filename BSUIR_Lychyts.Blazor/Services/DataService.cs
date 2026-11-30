using BSUIR_Lychyts.Domain.Entities;
using BSUIR_Lychyts.Domain.Models;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Text.Json;

namespace BSUIR_Lychyts.Blazor.Services
{
    public class DataService : IDataService
    {
        private readonly HttpClient _httpClient;
        private readonly string _pageSize;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public event Action? DataLoaded;

        public List<Category> Categories { get; set; } = new();
        public List<Dish> Dishes { get; set; } = new();
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public int TotalPages { get; set; } = 1;
        public int CurrentPage { get; set; } = 1;
        public Category? SelectedCategory { get; set; }

        public DataService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _pageSize = configuration["PageSize"] ?? "3";

            if (_httpClient.BaseAddress == null)
            {
                _httpClient.BaseAddress = new Uri(configuration["ApiUri"] ?? "https://localhost:7002/api/");
            }
        }

        public async Task GetCategoryListAsync()
        {
            var response = await _httpClient.GetAsync("Categories");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ResponseData<List<Category>>>(_jsonOptions);
                if (result?.Successfull == true && result.Data != null)
                {
                    Categories = result.Data;
                    Success = true;
                    ErrorMessage = string.Empty;
                }
                else
                {
                    Success = false;
                    ErrorMessage = result?.ErrorMessage ?? "Пустой ответ";
                }
            }
            else
            {
                Success = false;
                ErrorMessage = $"Ошибка HTTP: {response.StatusCode}";
            }
            DataLoaded?.Invoke();
        }

        public async Task GetProductListAsync()
        {
            var route = new StringBuilder("Dishes");
            var queryData = new List<KeyValuePair<string, string>>();

            if (CurrentPage > 1)
                queryData.Add(KeyValuePair.Create("pageNo", CurrentPage.ToString()));
            if (_pageSize != "3")
                queryData.Add(KeyValuePair.Create("pageSize", _pageSize));
            if (SelectedCategory != null)
                queryData.Add(KeyValuePair.Create("category", SelectedCategory.NormalizedName));

            if (queryData.Count > 0)
                route.Append(QueryString.Create(queryData));

            var response = await _httpClient.GetAsync(route.ToString());
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ResponseData<ListModel<Dish>>>(_jsonOptions);
                if (result?.Successfull == true && result.Data != null)
                {
                    Dishes = result.Data.Items;
                    TotalPages = result.Data.TotalPages;
                    CurrentPage = result.Data.CurrentPage;
                    Success = true;
                    ErrorMessage = string.Empty;
                }
                else
                {
                    Success = false;
                    ErrorMessage = result?.ErrorMessage ?? "Пустой ответ";
                }
            }
            else
            {
                Success = false;
                ErrorMessage = $"Ошибка HTTP: {response.StatusCode}";
            }
            DataLoaded?.Invoke();
        }
    }
}