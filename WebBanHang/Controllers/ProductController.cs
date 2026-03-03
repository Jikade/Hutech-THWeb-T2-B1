using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebBanHang.Models;
using WebBanHang.Repositories;

namespace WebBanHang.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IWebHostEnvironment _env;

        // Giới hạn 2MB và chỉ cho phép JPG, PNG
        private readonly long _maxFileSize = 2 * 1024 * 1024;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };

        public ProductController(IProductRepository productRepo, ICategoryRepository categoryRepo, IWebHostEnvironment env)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _env = env;
        }

        public IActionResult Index()
        {
            var products = _productRepo.GetAll();
            foreach (var p in products)
            {
                p.Category = _categoryRepo.GetAll().FirstOrDefault(c => c.Id == p.CategoryId);
            }
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                string mainImgUrl = "";
                List<string> galleryUrls = new List<string>();

                // Xử lý Main Image
                if (model.MainImage != null)
                {
                    if (!IsValidImage(model.MainImage, out string error))
                    {
                        ModelState.AddModelError("MainImage", error);
                    }
                    else
                    {
                        mainImgUrl = await SaveFileAsync(model.MainImage);
                    }
                }

                // Xử lý Gallery Images
                if (model.GalleryImages != null && model.GalleryImages.Count > 0)
                {
                    foreach (var file in model.GalleryImages)
                    {
                        if (!IsValidImage(file, out string error))
                        {
                            ModelState.AddModelError("GalleryImages", $"File {file.FileName}: {error}");
                        }
                        else
                        {
                            galleryUrls.Add(await SaveFileAsync(file));
                        }
                    }
                }

                if (ModelState.ErrorCount == 0)
                {
                    var product = new Product
                    {
                        Name = model.Name,
                        Price = model.Price,
                        CategoryId = model.CategoryId,
                        MainImageUrl = mainImgUrl,
                        GalleryImageUrls = galleryUrls
                    };
                    _productRepo.Add(product);
                    return RedirectToAction("Index");
                }
            }

            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "Id", "Name");
            return View(model);
        }

        // Action Update và Delete thực hiện tương tự bằng cách gọi repo tương ứng.

        private bool IsValidImage(IFormFile file, out string errorMessage)
        {
            errorMessage = "";
            if (file.Length > _maxFileSize)
            {
                errorMessage = "Kích thước tệp vượt quá 2MB.";
                return false;
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(ext))
            {
                errorMessage = "Chỉ chấp nhận các định dạng: .jpg, .jpeg, .png.";
                return false;
            }

            return true;
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/images/products/" + uniqueFileName;
        }

        // --- ACTION EDIT ---
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null) return NotFound();

            var model = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                ExistingMainImageUrl = product.MainImageUrl,
                ExistingGalleryImageUrls = product.GalleryImageUrls
            };

            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "Id", "Name", product.CategoryId);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = _productRepo.GetById(model.Id);
                if (product == null) return NotFound();

                // 1. Xử lý Main Image mới (nếu có)
                if (model.MainImage != null)
                {
                    if (!IsValidImage(model.MainImage, out string error))
                    {
                        ModelState.AddModelError("MainImage", error);
                    }
                    else
                    {
                        // Xóa ảnh cũ
                        DeleteFile(product.MainImageUrl);
                        // Lưu ảnh mới
                        product.MainImageUrl = await SaveFileAsync(model.MainImage);
                    }
                }

                // 2. Xử lý Gallery Images mới (nếu có)
                if (model.GalleryImages != null && model.GalleryImages.Count > 0)
                {
                    bool hasError = false;
                    var newGalleryUrls = new List<string>();

                    foreach (var file in model.GalleryImages)
                    {
                        if (!IsValidImage(file, out string error))
                        {
                            ModelState.AddModelError("GalleryImages", $"File {file.FileName}: {error}");
                            hasError = true;
                            break;
                        }
                        newGalleryUrls.Add(await SaveFileAsync(file));
                    }

                    if (!hasError)
                    {
                        // Xóa danh sách ảnh bộ sưu tập cũ
                        foreach (var oldUrl in product.GalleryImageUrls)
                        {
                            DeleteFile(oldUrl);
                        }
                        // Cập nhật danh sách mới
                        product.GalleryImageUrls = newGalleryUrls;
                    }
                }

                if (ModelState.ErrorCount == 0)
                {
                    // Cập nhật thông tin text
                    product.Name = model.Name;
                    product.Price = model.Price;
                    product.CategoryId = model.CategoryId;

                    _productRepo.Update(product);
                    return RedirectToAction("Index");
                }
            }

            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "Id", "Name", model.CategoryId);
            return View(model);
        }

        // --- ACTION DELETE ---
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null) return NotFound();

            product.Category = _categoryRepo.GetAll().FirstOrDefault(c => c.Id == product.CategoryId);
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _productRepo.GetById(id);
            if (product != null)
            {
                // 1. Xóa file ảnh đại diện vật lý
                DeleteFile(product.MainImageUrl);

                // 2. Xóa các file ảnh trong bộ sưu tập
                if (product.GalleryImageUrls != null)
                {
                    foreach (var url in product.GalleryImageUrls)
                    {
                        DeleteFile(url);
                    }
                }

                // 3. Xóa data khỏi Repository
                _productRepo.Delete(id);
            }
            return RedirectToAction("Index");
        }

        private void DeleteFile(string fileUrl)
        {
            if (!string.IsNullOrEmpty(fileUrl))
            {
                // Chuyển đổi URL (vd: /images/products/abc.jpg) thành đường dẫn vật lý
                var filePath = Path.Combine(_env.WebRootPath, fileUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
        }
    }
}
