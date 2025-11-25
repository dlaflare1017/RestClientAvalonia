using System.Text.Json.Serialization;

namespace StudentPayment.AvaloniaClient.Models;

public class AuthResponse
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }
    
    [JsonPropertyName("accessToken")]
    public string? AccessToken { get; set; }
    
    [JsonPropertyName("access_token")]
    public string? Access_Token { get; set; }
    
    [JsonPropertyName("jwt")]
    public string? Jwt { get; set; }
}

