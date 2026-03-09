namespace HMS.Domain.Entities;

public class Manager
{
    public int Id { get; set; } // Identity / PK
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PersonalNumber { get; set; } = string.Empty; // Unique
    public string Email { get; set; } = string.Empty; // Unique
    public string PhoneNumber { get; set; } = string.Empty;
    public int HotelId { get; set; }

    // Navigation Property
    public Hotel Hotel { get; set; } = null!;
}