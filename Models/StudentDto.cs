namespace StudentPayment.AvaloniaClient.Models;

public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int AdmissionYear { get; set; }
    public string SpecialtyCode { get; set; } = string.Empty;
    public decimal PaidAmount { get; set; }
}
