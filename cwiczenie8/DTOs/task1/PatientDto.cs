namespace cwiczenie8.DTOs.task1;

public class PatientDto
{
    public string Pesel { get; set; }= String.Empty;
    public string FirstName { get; set; }= String.Empty;
    public string LastName { get; set; } = String.Empty;
    public int Age { get; set; }
    public string Sex { get; set; } = String.Empty;
    public List<AdmissionDto> Admissions { get; set; } = new List<AdmissionDto>();
    public List<BedAssignmentDto> BedAssignments { get; set; } = new List<BedAssignmentDto>();
}