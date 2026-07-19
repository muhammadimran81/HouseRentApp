
using System.ComponentModel.DataAnnotations;

namespace HouseRentApp.Dtos
{
    

    public record HouseDetailDto(
        
        int Id, 
        
        [Required(ErrorMessage ="Address is required")] 
    string Address,
        [Required(ErrorMessage ="Country is required")]
    string Country,
        string? Description,
        [Range (1,double.MaxValue, ErrorMessage ="price must be greater than zero")]
        decimal Price, string? Photo);
}
