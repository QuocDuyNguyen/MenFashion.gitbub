using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using MaleFashion.Models;

namespace MaleFashion.Controllers
{
    public class ShoppingCartController : Controller
    {
        private malefashionEntities db = new malefashionEntities();

        public class CartCookieItem
        {
            public int VariantId { get; set; }
            public int Quantity { get; set; }
        }

        private USERS GetCurrentUser()
        {
            if (Session["User"] != null) return Session["User"] as USERS;
            return null;
        }

        private List<CartCookieItem> GetCartFromCookie()
        {
            var cartCookie = Request.Cookies["GuestCart"];
            if (cartCookie != null && !string.IsNullOrEmpty(cartCookie.Value))
            {
                try
                {
                    var serializer = new JavaScriptSerializer();
                    return serializer.Deserialize<List<CartCookieItem>>(cartCookie.Value);
                }
                catch { return new List<CartCookieItem>(); }
            }
            return new List<CartCookieItem>();
        }

        private void SaveCartToCookie(List<CartCookieItem> cartItems)
        {
            var serializer = new JavaScriptSerializer();
            var json = serializer.Serialize(cartItems);
            var cookie = new HttpCookie("GuestCart", json) { Expires = DateTime.Now.AddDays(30) };
            Response.Cookies.Add(cookie);
        }

        private void ClearCartCookie()
        {
            var cookie = new HttpCookie("GuestCart") { Expires = DateTime.Now.AddDays(-1) };
            Response.Cookies.Add(cookie);
        }

        private void MigrateCookieToDatabase(int userId)
        {
            var cookieItems = GetCartFromCookie();
            if (cookieItems.Any())
            {
                var cart = db.CART.FirstOrDefault(c => c.USER_ID == userId);
                if (cart == null)
                {
                    cart = new CART { USER_ID = userId, CREATED_AT = DateTime.Now };
                    db.CART.Add(cart);
                    db.SaveChanges();
                }

                foreach (var item in cookieItems)
                {
                    var dbItem = db.CART_ITEMS.FirstOrDefault(ci => ci.CART_ID == cart.CART_ID && ci.VARIANT_ID == item.VariantId);
                    if (dbItem != null)
                    {
                        dbItem.QUANTITY += item.Quantity;
                    }
                    else
                    {
                        var variant = db.PRODUCT_VARIANTS.Find(item.VariantId);
                        if (variant != null)
                        {
                            db.CART_ITEMS.Add(new CART_ITEMS
                            {
                                CART_ID = cart.CART_ID,
                                VARIANT_ID = item.VariantId,
                                QUANTITY = item.Quantity,
                                UNIT_PRICE = variant.PRICE
                            });
                        }
                    }
                }
                db.SaveChanges();
                ClearCartCookie();
            }
        }

        private List<CartItemViewModel> GetCartService()
        {
            var user = GetCurrentUser();
            var viewModels = new List<CartItemViewModel>();

            if (user != null) // Đã đăng nhập
            {
                MigrateCookieToDatabase(user.USER_ID);
                var cart = db.CART.FirstOrDefault(c => c.USER_ID == user.USER_ID);
                if (cart != null)
                {
                    var cartItems = db.CART_ITEMS.Where(ci => ci.CART_ID == cart.CART_ID).ToList();
                    foreach (var item in cartItems)
                    {
                        var img = item.PRODUCT_VARIANTS.PRODUCTS.PRODUCT_IMAGES.FirstOrDefault(i => i.IS_THUMBNAIL == true);

                        viewModels.Add(new CartItemViewModel
                        {
                            ProductId = item.PRODUCT_VARIANTS.PRODUCT_ID,
                            VariantId = item.VARIANT_ID,
                            Name = item.PRODUCT_VARIANTS.PRODUCTS.PRODUCT_NAME,
                            UnitPrice = item.UNIT_PRICE ?? item.PRODUCT_VARIANTS.PRICE,
                            Quantity = item.QUANTITY,
                            Size = item.PRODUCT_VARIANTS.SIZES.SIZE_NAME,
                            Color = item.PRODUCT_VARIANTS.COLORS.COLOR_NAME,
                            ImagePath = img?.IMAGE_URL ?? "~/dist/img/product/product-2.jpg"
                        });
                    }
                }
            }
            else // Khách vãng lai (Cookie)
            {
                var cookieItems = GetCartFromCookie();
                if (cookieItems.Any())
                {
                    var variantIds = cookieItems.Select(x => x.VariantId).ToList();
                    var variants = db.PRODUCT_VARIANTS.Where(v => variantIds.Contains(v.VARIANT_ID)).ToList();

                    foreach (var cItem in cookieItems)
                    {
                        var dbInfo = variants.FirstOrDefault(v => v.VARIANT_ID == cItem.VariantId);
                        if (dbInfo != null)
                        {
                            var img = dbInfo.PRODUCTS.PRODUCT_IMAGES.FirstOrDefault(i => i.IS_THUMBNAIL == true);
                            viewModels.Add(new CartItemViewModel
                            {
                                ProductId = dbInfo.PRODUCT_ID,
                                VariantId = cItem.VariantId,
                                Name = dbInfo.PRODUCTS.PRODUCT_NAME,
                                UnitPrice = dbInfo.PRICE,
                                Quantity = cItem.Quantity,
                                Size = dbInfo.SIZES.SIZE_NAME,
                                Color = dbInfo.COLORS.COLOR_NAME,
                                ImagePath = img?.IMAGE_URL ?? "~/dist/img/product/product-2.jpg"
                            });
                        }
                    }
                }
            }
            return viewModels;
        }

        public ActionResult Cart()
        {
            var items = GetCartService();
            return View(items);
        }

        // --- ADD: Hỗ trợ cả GET (Link) và POST (Form), mặc định số lượng là 1 ---
        public ActionResult Add(int id, int quantity = 1)
        {
            if (quantity < 1) quantity = 1;
            int variantId = id;

            var user = GetCurrentUser();

            if (user != null)
            {
                var cart = db.CART.FirstOrDefault(c => c.USER_ID == user.USER_ID);
                if (cart == null)
                {
                    cart = new CART { USER_ID = user.USER_ID, CREATED_AT = DateTime.Now };
                    db.CART.Add(cart);
                    db.SaveChanges();
                }

                var cartItem = db.CART_ITEMS.FirstOrDefault(ci => ci.CART_ID == cart.CART_ID && ci.VARIANT_ID == variantId);
                if (cartItem != null)
                {
                    cartItem.QUANTITY += quantity;
                }
                else
                {
                    var variant = db.PRODUCT_VARIANTS.Find(variantId);
                    if (variant != null)
                    {
                        db.CART_ITEMS.Add(new CART_ITEMS
                        {
                            CART_ID = cart.CART_ID,
                            VARIANT_ID = variantId,
                            QUANTITY = quantity,
                            UNIT_PRICE = variant.PRICE
                        });
                    }
                }
                db.SaveChanges();
            }
            else
            {
                var cookieItems = GetCartFromCookie();
                var item = cookieItems.FirstOrDefault(x => x.VariantId == variantId);
                if (item != null) item.Quantity += quantity;
                else cookieItems.Add(new CartCookieItem { VariantId = variantId, Quantity = quantity });
                SaveCartToCookie(cookieItems);
            }
            return RedirectToAction("Cart");
        }

        // --- UPDATE CART: Được gọi bởi JS để cập nhật số lượng ---
        public ActionResult UpdateCart(int id, int quantity)
        {
            if (quantity < 1) quantity = 1;
            var user = GetCurrentUser();

            if (user != null)
            {
                var cart = db.CART.FirstOrDefault(c => c.USER_ID == user.USER_ID);
                if (cart != null)
                {
                    var item = db.CART_ITEMS.FirstOrDefault(ci => ci.CART_ID == cart.CART_ID && ci.VARIANT_ID == id);
                    if (item != null)
                    {
                        item.QUANTITY = quantity;
                        db.SaveChanges();
                    }
                }
            }
            else
            {
                var cookieItems = GetCartFromCookie();
                var item = cookieItems.FirstOrDefault(x => x.VariantId == id);
                if (item != null)
                {
                    item.Quantity = quantity;
                    SaveCartToCookie(cookieItems);
                }
            }
            return RedirectToAction("Cart");
        }

        public ActionResult Remove(int id)
        {
            var user = GetCurrentUser();
            if (user != null)
            {
                var cart = db.CART.FirstOrDefault(c => c.USER_ID == user.USER_ID);
                if (cart != null)
                {
                    var item = db.CART_ITEMS.FirstOrDefault(ci => ci.CART_ID == cart.CART_ID && ci.VARIANT_ID == id);
                    if (item != null)
                    {
                        db.CART_ITEMS.Remove(item);
                        db.SaveChanges();
                    }
                }
            }
            else
            {
                var cookieItems = GetCartFromCookie();
                var item = cookieItems.FirstOrDefault(x => x.VariantId == id);
                if (item != null)
                {
                    cookieItems.Remove(item);
                    SaveCartToCookie(cookieItems);
                }
            }
            return RedirectToAction("Cart");
        }

        public ActionResult Checkout()
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                TempData["Message"] = "Vui lòng đăng nhập để thanh toán!";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Checkout", "ShoppingCart") });
            }

            var cartItems = GetCartService();
            if (cartItems == null || !cartItems.Any()) return RedirectToAction("Products", "Shop");

            ViewBag.CartItems = cartItems;
            ViewBag.TotalAmount = cartItems.Sum(x => x.LineTotal);

            return View(new OrderViewModel
            {
                FirstName = user.FIRST_NAME,
                LastName = user.LAST_NAME,
                Email = user.EMAIL,
                Phone = user.PHONE,
                Address = user.ADDRESS
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(OrderViewModel model)
        {
            var user = GetCurrentUser();
            if (user == null) return RedirectToAction("Login", "Account");

            var cartItems = GetCartService();
            if (ModelState.IsValid && cartItems.Any())
            {
                var order = new ORDERS
                {
                    USER_ID = user.USER_ID,
                    ORDER_DATE = DateTime.Now,
                    STATUS = "Pending",
                    BILLING_NAME = model.FirstName + " " + model.LastName,
                    BILLING_PHONE = model.Phone,
                    BILLING_EMAIL = model.Email,
                    SHIPPING_ADDRESS = model.Address + ", " + model.City,
                    ORDER_NOTES = model.Note,
                    PAYMENT_METHOD = "COD"
                };
                db.ORDERS.Add(order);
                db.SaveChanges();

                foreach (var item in cartItems)
                {
                    db.ORDER_ITEMS.Add(new ORDER_ITEMS
                    {
                        ORDER_ID = order.ORDER_ID,
                        VARIANT_ID = item.VariantId,
                        QUANTITY = item.Quantity,
                        UNIT_PRICE = item.UnitPrice
                    });
                }

                var cart = db.CART.FirstOrDefault(c => c.USER_ID == user.USER_ID);
                if (cart != null)
                {
                    var dbItems = db.CART_ITEMS.Where(c => c.CART_ID == cart.CART_ID);
                    db.CART_ITEMS.RemoveRange(dbItems);
                    db.SaveChanges();
                }
                return RedirectToAction("OrderSuccess", new { id = order.ORDER_ID });
            }

            ViewBag.CartItems = cartItems;
            ViewBag.TotalAmount = cartItems.Sum(x => x.LineTotal);
            return View(model);
        }

        public ActionResult OrderSuccess(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}