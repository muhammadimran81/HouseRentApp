namespace HouseRentApp.Models
{
    public class BidEntity
    {
        public int Id { get; set; }
        public int HouseId { get; set; }
        
        public HouseEntity? House { get; set; }
        public string Bidder { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
