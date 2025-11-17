using System.Text.Json.Serialization;

namespace StudentPayment.AvaloniaClient.Models;

public class PriceListDto
{
    public string SpecialtyCode { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public decimal AnnualFee { get; set; }

    // Клиентский флаг – нужна для понимания, POST это или PUT.
    // На сервер не отправляем.
    [JsonIgnore]
    public bool IsNew { get; set; }
}
