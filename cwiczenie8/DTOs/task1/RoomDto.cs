using cwiczenie8.DTOs.task1;

public class RoomDto
{
    public string Id { get; set; } = String.Empty;
    public bool HasTv { get; set; }
    public WardDto Ward { get; set; } =  new WardDto();
}