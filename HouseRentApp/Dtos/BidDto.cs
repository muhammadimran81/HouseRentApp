using System.ComponentModel.DataAnnotations;

public record BidDto
    (
    int Id,
    int HouseId,
    [Required(ErrorMessage ="Bidder is required")]
    string Bidder,
    decimal Amount);