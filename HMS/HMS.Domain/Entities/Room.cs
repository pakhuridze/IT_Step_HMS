namespace HMS.Domain.Entities;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int HotelId { get; set; }

    // Navigation Properties
    public Hotel Hotel { get; set; } = null!;
    public ICollection<ReservationRoom> ReservationRooms { get; set; } = new List<ReservationRoom>();
}