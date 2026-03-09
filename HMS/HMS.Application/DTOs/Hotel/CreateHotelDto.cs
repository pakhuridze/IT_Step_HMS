namespace HMS.Application.DTOs.Hotel;

public class CreateHotelDto
{
    public string Name { get; set; } = string.Empty;
    public int Rating { get; set; } // დავალების მიხედვით უნდა იყოს 1-დან 5-მდე
    public string Country { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}