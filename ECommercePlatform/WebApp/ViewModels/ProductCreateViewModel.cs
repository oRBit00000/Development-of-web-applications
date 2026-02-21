namespace WebApp.ViewModels
{
    public class ProductCreateViewModel
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public int? CountryId { get; set; }
        public List<int> SelectedTagIds { get; set; } = new();
        public List<WebApp.Models.Tag> Tags { get; set; } = new();
    }
} 