public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public int AdmissionYear { get; set; }

    // БЫЛО SpecialtyCode –> СТАЛО SpecialtyName
    public string SpecialtyName { get; set; } = null!;

    public decimal PaidAmount { get; set; }
}
