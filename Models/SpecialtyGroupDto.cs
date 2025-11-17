using System.Collections.Generic;

namespace StudentPayment.AvaloniaClient.Models;

public class SpecialtyGroupDto
{
    public string SpecialtyCode { get; set; } = string.Empty;
    public string SpecialtyName { get; set; } = string.Empty;
    public List<StudentPaymentDto> Students { get; set; } = new();
}
