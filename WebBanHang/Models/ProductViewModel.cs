using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 100000000, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        // Existing URLs (dùng khi Update)
        public string? ExistingMainImageUrl { get; set; }
        public List<string> ExistingGalleryImageUrls { get; set; } = new List<string>();

        // Upload Files
        public IFormFile? MainImage { get; set; }
        public List<IFormFile>? GalleryImages { get; set; }
    }
}
