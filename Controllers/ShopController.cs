using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MaleFashion.Models; // Đảm bảo đã using Models

namespace MaleFashion.Controllers
{
    public class ShopController : Controller
    {
        // Kiểm tra lại tên class entities của bạn (trong file edmx).
        // Nếu file edmx tên MaleFashion.edmx thì thường là MaleFashionEntities
        private malefashionEntities db = new malefashionEntities();

        // GET: Shop/Products
        public ActionResult Products(string search, int? categoryId, int? brandId, string sortBy, int? minPrice, int? maxPrice, string tag)
        {
            // 1. Khởi tạo truy vấn
            var query = db.PRODUCTS
                .Include("PRODUCT_IMAGES")
                .Include("PRODUCT_VARIANTS")
                .Include("CATEGORIES")
                .Include("TAGS") // <--- SỬA LỖI 1: Dùng "TAGS" thay vì "PRODUCT_TAGS"
                .AsQueryable();

            // 2. Lọc theo từ khóa (Search)
            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim();
                query = query.Where(p => p.PRODUCT_NAME.Contains(search) || p.DESCRIPTION.Contains(search));
                ViewBag.SearchTerm = search;
            }

            // 3. Lọc theo Danh mục (Category) --> SỬA LỖI 2: Logic cũ bị copy nhầm từ phần Tag
            if (categoryId.HasValue)
            {
                // Lọc sản phẩm thuộc danh mục cha hoặc danh mục con
                query = query.Where(p => p.CATEGORY_ID == categoryId || p.CATEGORIES.PARENT_ID == categoryId);
                ViewBag.CurrentCategoryId = categoryId;
            }

            // 4. Lọc theo Thương hiệu (Brand)
            if (brandId.HasValue)
            {
                query = query.Where(p => p.BRAND_ID == brandId);
            }

            // 5. Lọc theo TAG
            if (!string.IsNullOrEmpty(tag))
            {
                // Lấy sản phẩm có chứa TagName tương ứng (Dùng p.TAGS)
                query = query.Where(p => p.TAGS.Any(t => t.TAG_NAME == tag));
                ViewBag.CurrentTag = tag;
            }

            // 6. Lọc theo Giá (Price)
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.PRODUCT_VARIANTS.Any(v => v.PRICE >= minPrice.Value));
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.PRODUCT_VARIANTS.Any(v => v.PRICE <= maxPrice.Value));
            }

            // 7. Sắp xếp (Sort)
            switch (sortBy)
            {
                case "price_asc":
                    query = query.OrderBy(p => p.PRODUCT_VARIANTS.Min(v => v.PRICE));
                    break;
                case "price_desc":
                    query = query.OrderByDescending(p => p.PRODUCT_VARIANTS.Min(v => v.PRICE));
                    break;
                case "newest":
                    query = query.OrderByDescending(p => p.CREATED_AT);
                    break;
                default:
                    query = query.OrderByDescending(p => p.IS_NEW_ARRIVAL).ThenBy(p => p.PRODUCT_NAME);
                    break;
            }

            // 8. Thực thi truy vấn
            var result = query.ToList();

            // 9. Map sang ViewModel
            var productViewModels = result.Select(p => new ProductViewModel
            {
                Id = p.PRODUCT_ID,
                Name = p.PRODUCT_NAME,
                Price = p.PRODUCT_VARIANTS.Any() ? p.PRODUCT_VARIANTS.Min(v => v.PRICE) : 0,
                ImagePath = p.PRODUCT_IMAGES.FirstOrDefault(i => i.IS_THUMBNAIL == true)?.IMAGE_URL
                            ?? p.PRODUCT_IMAGES.FirstOrDefault()?.IMAGE_URL
                            ?? "~/dist/img/product/product-2.jpg",
                Rating = p.RATING.HasValue ? (int)Math.Round(p.RATING.Value) : 5,
                IsNew = p.IS_NEW_ARRIVAL ?? false,
                IsSale = p.IS_HOT_SALE ?? false
            }).ToList();

            // 10. Tạo dữ liệu cho Sidebar
            var sidebar = new SidebarViewModel
            {
                Categories = db.CATEGORIES.Select(c => new CategoryItem
                {
                    Id = c.CATEGORY_ID,
                    Name = c.CATEGORY_NAME,
                    Count = c.PRODUCTS.Count()
                }).ToList(),

                Brands = db.BRANDS.Select(b => new BrandItem
                {
                    Id = b.BRAND_ID,
                    Name = b.BRAND_NAME
                }).ToList(),

                Tags = db.TAGS.Select(t => t.TAG_NAME).ToList(),
                Sizes = db.SIZES.Select(s => s.SIZE_NAME).ToList(),
                Colors = db.COLORS.Select(c => c.COLOR_NAME).ToList(),
                PriceRanges = new List<string> { "$0 - $50", "$50 - $100", "$100 - $150", "150+" }
            };

            var vm = new ProductListViewModel
            {
                Products = productViewModels,
                Sidebar = sidebar
            };

            return View(vm);
        }

        // GET: Shop/Details/5
        public ActionResult Details(int id = 0)
        {
            if (id == 0) return RedirectToAction("Products");

            var productEntity = db.PRODUCTS.Find(id);
            if (productEntity == null) return HttpNotFound();

            var currentProduct = new ProductViewModel
            {
                Id = productEntity.PRODUCT_ID,
                Name = productEntity.PRODUCT_NAME,
                Price = productEntity.PRODUCT_VARIANTS.Any() ? productEntity.PRODUCT_VARIANTS.Min(v => v.PRICE) : 0,
                Rating = productEntity.RATING.HasValue ? (int)Math.Round(productEntity.RATING.Value) : 5,
                Description = productEntity.DESCRIPTION,
                ImagePath = productEntity.PRODUCT_IMAGES.FirstOrDefault(i => i.IS_THUMBNAIL == true)?.IMAGE_URL
                            ?? productEntity.PRODUCT_IMAGES.FirstOrDefault()?.IMAGE_URL,
                Gallery = productEntity.PRODUCT_IMAGES.Select(i => i.IMAGE_URL).ToList()
            };

            // Lấy sản phẩm liên quan
            var relatedEntities = db.PRODUCTS
                .Where(p => p.CATEGORY_ID == productEntity.CATEGORY_ID && p.PRODUCT_ID != id)
                .Take(4)
                .ToList();

            var relatedProducts = relatedEntities.Select(p => new ProductViewModel
            {
                Id = p.PRODUCT_ID,
                Name = p.PRODUCT_NAME,
                Price = p.PRODUCT_VARIANTS.Any() ? p.PRODUCT_VARIANTS.Min(v => v.PRICE) : 0,
                ImagePath = p.PRODUCT_IMAGES.FirstOrDefault(i => i.IS_THUMBNAIL == true)?.IMAGE_URL
                            ?? p.PRODUCT_IMAGES.FirstOrDefault()?.IMAGE_URL,
                Rating = p.RATING.HasValue ? (int)Math.Round(p.RATING.Value) : 5,
                IsSale = p.IS_HOT_SALE ?? false,
                IsNew = p.IS_NEW_ARRIVAL ?? false
            }).ToList();

            ViewBag.CurrentProduct = currentProduct;
            return View(relatedProducts);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}