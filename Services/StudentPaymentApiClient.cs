using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System;
using System.Net;
using StudentPayment.AvaloniaClient.Models;

namespace StudentPayment.AvaloniaClient.Services;

public class StudentPaymentApiClient
{
    private readonly HttpClient _http;
    private string? _token;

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
            BaseAddress = new Uri("http://localhost:5000/")
        };

        return new StudentPaymentApiClient(http);
    }

    private void SetAuthorizationHeader()
    {
        if (!string.IsNullOrEmpty(_token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        }
        else
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }

    // ---------- Auth ----------

    public async Task<string?> LoginAsync(LoginViewModel loginViewModel)
    {
        var response = await _http.PostAsJsonAsync("api/Auth/login", loginViewModel);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            var reason = $"{(int)response.StatusCode} ({response.ReasonPhrase})";
            throw new Exception($"Ошибка при авторизации: {reason}. {errorContent}");
        }

        // Read response content
        var contentString = await response.Content.ReadAsStringAsync();
        
        // Parse as AuthResponse
        AuthResponse? authResponse;
        try
        {
            authResponse = JsonSerializer.Deserialize<AuthResponse>(contentString);
        }
        catch (Exception ex)
        {
            throw new Exception($"Ошибка парсинга ответа от сервера: {ex.Message}");
        }
        
        if (authResponse == null)
        {
            throw new Exception("Ответ от сервера пустой или имеет неверный формат");
        }
        
        // Try different property names
        _token = authResponse.Token 
              ?? authResponse.AccessToken 
              ?? authResponse.Access_Token 
              ?? authResponse.Jwt;
        
        // Check if token was extracted successfully
        if (string.IsNullOrEmpty(_token))
        {
            throw new Exception("Токен не найден в ответе сервера. Проверьте формат ответа API.");
        }
        
        SetAuthorizationHeader();
        
        return _token;
    }

    public void SetToken(string? token)
    {
        _token = token;
        SetAuthorizationHeader();
    }

    public void Logout()
    {
        _token = null;
        SetAuthorizationHeader();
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
