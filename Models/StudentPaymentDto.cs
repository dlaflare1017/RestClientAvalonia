namespace StudentPayment.AvaloniaClient.Models;

public class StudentPaymentDto
{
    public string? FullName { get; set; }
    public int AdmissionYear { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal AnnualFee { get; set; }
    public decimal Delta { get; set; }
}
