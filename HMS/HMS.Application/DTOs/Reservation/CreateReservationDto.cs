namespace HMS.Application.DTOs.Reservation;

public class CreateReservationDto
{
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestId { get; set; }
    public List<int> RoomIds { get; set; } = new(); // ოთახების სია, რომლის დაჯავშნაც სურს
}