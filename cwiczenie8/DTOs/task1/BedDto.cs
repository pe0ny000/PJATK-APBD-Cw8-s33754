namespace cwiczenie8.DTOs.task1;

public class BedDto
{
    public int Id { get; set; }
    public BedTypeDto BedType { get; set; } = new BedTypeDto();
    public RoomDto Room { get; set; } =  new RoomDto();
}