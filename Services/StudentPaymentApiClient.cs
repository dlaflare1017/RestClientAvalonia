using System.Net.Http;
using System.Net.Http.Json;
using StudentPayment.AvaloniaClient.Models;

namespace StudentPayment.AvaloniaClient.Services;

public class StudentPaymentApiClient
{
    private readonly HttpClient _http;

    public StudentPaymentApiClient(HttpClient http)
    {
        _http = http;
    }

    public static StudentPaymentApiClient CreateDefault()
    {
        var handler = new HttpClientHandler
        {
            UseProxy = false
        };

        var http = new HttpClient(handler)
        {
            // У тебя API слушает тут:
            // Now listening on: http://localhost:5005
            BaseAddress = new Uri("http://localhost:5005/")
        };

        return new StudentPaymentApiClient(http);
    }

    // ---------- Students ----------

    public async Task<List<StudentDto>> GetStudentsAsync()
    {
        var response = await _http.GetAsync("api/Students");
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при запросе /api/Students: " + reason);
        }

        var result = await response.Content.ReadFromJsonAsync<List<StudentDto>>();
        return result ?? new List<StudentDto>();
    }

    public async Task<StudentDto?> CreateStudentAsync(StudentDto student)
    {
        var response = await _http.PostAsJsonAsync("api/Students", student);
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при создании студента: " + reason);
        }

        return await response.Content.ReadFromJsonAsync<StudentDto>();
    }

    public async Task UpdateStudentAsync(StudentDto student)
    {
        var response = await _http.PutAsJsonAsync($"api/Students/{student.Id}", student);
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при обновлении студента: " + reason);
        }
    }

    public async Task DeleteStudentAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/Students/{id}");
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при удалении студента: " + reason);
        }
    }

    // ---------- PriceLists ----------

    public async Task<List<PriceListDto>> GetPriceListsAsync()
    {
        var response = await _http.GetAsync("api/PriceLists");
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при запросе /api/PriceLists: " + reason);
        }

        var result = await response.Content.ReadFromJsonAsync<List<PriceListDto>>();
        return result ?? new List<PriceListDto>();
    }

    public async Task CreatePriceListAsync(PriceListDto price)
    {
        var response = await _http.PostAsJsonAsync("api/PriceLists", price);
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при создании записи прайс-листа: " + reason);
        }
    }

    public async Task UpdatePriceListAsync(string code, PriceListDto price)
    {
        var response = await _http.PutAsJsonAsync($"api/PriceLists/{code}", price);
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при обновлении прайс-листа: " + reason);
        }
    }

    public async Task DeletePriceListAsync(string code)
    {
        var response = await _http.DeleteAsync($"api/PriceLists/{code}");
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при удалении прайс-листа: " + reason);
        }
    }

    // ---------- Aggregated (overpaid / debtors) ----------

    public async Task<List<SpecialtyGroupDto>> GetOverpaidAsync()
    {
        var response = await _http.GetAsync("api/Students/overpaid");
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при запросе /api/Students/overpaid: " + reason);
        }

        var result = await response.Content.ReadFromJsonAsync<List<SpecialtyGroupDto>>();
        return result ?? new List<SpecialtyGroupDto>();
    }

    public async Task<List<SpecialtyGroupDto>> GetDebtorsAsync()
    {
        var response = await _http.GetAsync("api/Students/debtors");
        if (!response.IsSuccessStatusCode)
        {
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception("Ошибка при запросе /api/Students/debtors: " + reason);
        }

        var result = await response.Content.ReadFromJsonAsync<List<SpecialtyGroupDto>>();
        return result ?? new List<SpecialtyGroupDto>();
    }
}
