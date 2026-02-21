namespace WebAPI.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int CountryId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
    }
} 