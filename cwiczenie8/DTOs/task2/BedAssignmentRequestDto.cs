namespace cwiczenie8.DTOs.task2;

public class BedAssignmentRequestDto
{
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public string BedType { get; set; } = String.Empty;
    public string Ward { get; set; } = String.Empty;
}