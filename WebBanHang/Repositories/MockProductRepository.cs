using WebBanHang.Models;

namespace WebBanHang.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private List<Product> _products = new List<Product>();

        public IEnumerable<Product> GetAll() => _products;

        public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            product.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.CategoryId = product.CategoryId;
                existing.MainImageUrl = product.MainImageUrl;
                existing.GalleryImageUrls = product.GalleryImageUrls;
            }
        }

        public void Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null) _products.Remove(product);
        }
    }
}
