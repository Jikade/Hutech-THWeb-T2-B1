using WebBanHang.Models;

namespace WebBanHang.Repositories
{
    public class MockCategoryRepository : ICategoryRepository
    {
        private List<Category> _categories;
        public MockCategoryRepository()
        {
            _categories = new List<Category>
            {
                new Category { Id = 1, Name = "Điện thoại" },
                new Category { Id = 2, Name = "Laptop" },
                new Category { Id = 3, Name = "Máy tính bảng" },
                new Category { Id = 4, Name = "TV" },
                new Category { Id = 5, Name = "Tủ lạnh" },
                new Category { Id = 6, Name = "Máy lạnh" },
                new Category { Id = 7, Name = "Máy giặt" },
                new Category { Id = 8, Name = "Bàn là ủi" },
                new Category { Id = 9, Name = "Bóng đèn" },
                new Category { Id = 10, Name = "Dây cáp" },
                new Category { Id = 11, Name = "Ổ điện" },
                new Category { Id = 12, Name = "Router" }
            };
        }
        public IEnumerable<Category> GetAll() => _categories;
    }
}
