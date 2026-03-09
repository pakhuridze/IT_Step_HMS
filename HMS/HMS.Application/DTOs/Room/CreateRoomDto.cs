namespace HMS.Application.DTOs.Room;

public class CreateRoomDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; } // ვალიდაციას სერვისში გავაკეთებთ (> 0)
}