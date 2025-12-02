using System;
using System.Linq;
using System.Web.Mvc;
using MaleFashion.Models;

namespace MaleFashion.Controllers
{
    public class WishlistController : Controller
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Wishlist (Trang danh sách yêu thích)
        public ActionResult Index()
        {
            // Tạm thời lấy User ID = 1 (sau này thay bằng Session["User"])
            int userId = 1;

            // Lấy danh sách sản phẩm trong Wishlist của user này
            var wishlistItems = db.WISHLIST
                .Where(w => w.USER_ID == userId)
                .Select(w => w.PRODUCTS) // Điều hướng sang bảng Product
                .ToList();

            // Chuyển đổi sang ViewModel để hiển thị
            var viewModels = wishlistItems.Select(p => new ProductViewModel
            {
                Id = p.PRODUCT_ID,
                Name = p.PRODUCT_NAME,
                Price = p.PRODUCT_VARIANTS.Any() ? p.PRODUCT_VARIANTS.Min(v => v.PRICE) : 0,
                ImagePath = p.PRODUCT_IMAGES.FirstOrDefault(i => i.IS_THUMBNAIL == true)?.IMAGE_URL
                            ?? p.PRODUCT_IMAGES.FirstOrDefault()?.IMAGE_URL
                            ?? "~/dist/img/product/product-2.jpg",
                Rating = p.RATING.HasValue ? (int)Math.Round(p.RATING.Value) : 5,
                IsSale = p.IS_HOT_SALE ?? false,
                IsNew = p.IS_NEW_ARRIVAL ?? false
            }).ToList();

            return View(viewModels);
        }

        // GET: Wishlist/Add/5 (Thêm sản phẩm vào Wishlist)
        public ActionResult Add(int productId)
        {
            int userId = 1; // User mặc định

            // Kiểm tra xem đã có trong danh sách chưa
            var exists = db.WISHLIST.Any(w => w.USER_ID == userId && w.PRODUCT_ID == productId);

            if (!exists)
            {
                var item = new WISHLIST
                {
                    USER_ID = userId,
                    PRODUCT_ID = productId
                };
                db.WISHLIST.Add(item);
                db.SaveChanges();
            }

            // Thêm xong chuyển hướng về trang danh sách yêu thích
            return RedirectToAction("Index");
        }

        // GET: Wishlist/Remove/5 (Xóa sản phẩm khỏi Wishlist)
        public ActionResult Remove(int productId)
        {
            int userId = 1;

            var item = db.WISHLIST.FirstOrDefault(w => w.USER_ID == userId && w.PRODUCT_ID == productId);
            if (item != null)
            {
                db.WISHLIST.Remove(item);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}