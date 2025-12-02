
/* ====================================================
 * Nhóm 1: Quản lý Sản phẩm & Danh mục
 ==================================================== */
-- 1. Bảng CATEGORIES (Danh mục)
CREATE TABLE [CATEGORIES] (
  [CATEGORY_ID] INT PRIMARY KEY IDENTITY(1,1),
  [CATEGORY_NAME] NVARCHAR(255) NOT NULL, -- Tên danh mục (ví dụ: Men, Women, Bags)
  [PARENT_ID] INT DEFAULT NULL,         -- Để làm danh mục đa cấp (cha-con)
  FOREIGN KEY ([PARENT_ID]) REFERENCES [CATEGORIES] ([CATEGORY_ID])
);

-- 2. Bảng BRANDS (Thương hiệu)
CREATE TABLE [BRANDS] (
  [BRAND_ID] INT PRIMARY KEY IDENTITY(1,1),
  [BRAND_NAME] NVARCHAR(255) NOT NULL -- Tên thương hiệu (ví dụ: Louis Vuitton, Gucci)
);

-- 3. Bảng TAGS (Thẻ)
CREATE TABLE [TAGS] (
  [TAG_ID] INT PRIMARY KEY IDENTITY(1,1),
  [TAG_NAME] NVARCHAR(100) NOT NULL UNIQUE -- Tên tag (ví dụ: Fashio, Hats)
);

-- 4. Bảng SIZES (Kích cỡ)
CREATE TABLE [SIZES] (
  [SIZE_ID] INT PRIMARY KEY IDENTITY(1,1),
  [SIZE_NAME] NVARCHAR(50) NOT NULL UNIQUE -- Tên size (ví dụ: S, M, L, XL)
);

-- 5. Bảng COLORS (Màu sắc)
CREATE TABLE [COLORS] (
  [COLOR_ID] INT PRIMARY KEY IDENTITY(1,1),
  [COLOR_NAME] NVARCHAR(100) NOT NULL, -- Tên màu (ví dụ: Black, Grey)
  [COLOR_CODE] VARCHAR(7)              -- Mã màu Hex (ví dụ: #000000)
);

-- 6. Bảng PRODUCTS (Sản phẩm)
CREATE TABLE [PRODUCTS] (
  [PRODUCT_ID] INT PRIMARY KEY IDENTITY(1,1),
  [PRODUCT_NAME] NVARCHAR(255) NOT NULL,  -- Tên sản phẩm
  [CATEGORY_ID] INT,                      -- Khóa ngoại tới CATEGORIES
  [BRAND_ID] INT,                         -- Khóa ngoại tới BRANDS
  [SHORT_DESCRIPTION] NVARCHAR(500),      -- Mô tả ngắn
  [DESCRIPTION] NVARCHAR(MAX),            -- Mô tả chi tiết
  [RATING] DECIMAL(2,1) DEFAULT 0.0,      -- Điểm xếp hạng trung bình
  [IS_NEW_ARRIVAL] BIT DEFAULT 0,          -- Cờ cho sản phẩm "New Arrivals"
  [IS_HOT_SALE] BIT DEFAULT 0,            -- Cờ cho sản phẩm "Hot Sales"
  [IS_BEST_SELLER] BIT DEFAULT 0,         -- Cờ cho sản phẩm "Best Sellers"
  [CREATED_AT] DATETIME DEFAULT GETDATE(), -- Ngày tạo sản phẩm
  FOREIGN KEY ([CATEGORY_ID]) REFERENCES [CATEGORIES] ([CATEGORY_ID]) ON DELETE SET NULL,
  FOREIGN KEY ([BRAND_ID]) REFERENCES [BRANDS] ([BRAND_ID]) ON DELETE SET NULL
);

-- 7. Bảng PRODUCT_VARIANTS (Biến thể sản phẩm)
CREATE TABLE [PRODUCT_VARIANTS] (
  [VARIANT_ID] INT PRIMARY KEY IDENTITY(1,1),
  [PRODUCT_ID] INT NOT NULL,    -- Khóa ngoại tới PRODUCTS
  [SIZE_ID] INT,                -- Khóa ngoại tới SIZES
  [COLOR_ID] INT,               -- Khóa ngoại tới COLORS
  [SKU] VARCHAR(100) UNIQUE,    -- Mã SKU
  [PRICE] DECIMAL(10,2) NOT NULL, -- Giá của biến thể này
  [STOCK] INT NOT NULL DEFAULT 0, -- Số lượng tồn kho
  FOREIGN KEY ([PRODUCT_ID]) REFERENCES [PRODUCTS] ([PRODUCT_ID]) ON DELETE CASCADE,
  FOREIGN KEY ([SIZE_ID]) REFERENCES [SIZES] ([SIZE_ID]) ON DELETE SET NULL,
  FOREIGN KEY ([COLOR_ID]) REFERENCES [COLORS] ([COLOR_ID]) ON DELETE SET NULL
);

-- 8. Bảng PRODUCT_IMAGES (Ảnh sản phẩm)
CREATE TABLE [PRODUCT_IMAGES] (
  [IMAGE_ID] INT PRIMARY KEY IDENTITY(1,1),
  [PRODUCT_ID] INT NOT NULL,       -- Khóa ngoại tới PRODUCTS
  [IMAGE_URL] VARCHAR(255) NOT NULL, -- Đường dẫn ảnh
  [IS_THUMBNAIL] BIT DEFAULT 0,    -- Cờ xác định ảnh đại diện
  FOREIGN KEY ([PRODUCT_ID]) REFERENCES [PRODUCTS] ([PRODUCT_ID]) ON DELETE CASCADE
);

-- 9. Bảng PRODUCT_TAGS (Thẻ của sản phẩm)
CREATE TABLE [PRODUCT_TAGS] (
  [PRODUCT_ID] INT NOT NULL, -- Khóa ngoại tới PRODUCTS
  [TAG_ID] INT NOT NULL,     -- Khóa ngoại tới TAGS
  PRIMARY KEY ([PRODUCT_ID], [TAG_ID]),
  FOREIGN KEY ([PRODUCT_ID]) REFERENCES [PRODUCTS] ([PRODUCT_ID]) ON DELETE CASCADE,
  FOREIGN KEY ([TAG_ID]) REFERENCES [TAGS] ([TAG_ID]) ON DELETE CASCADE
);

/* ====================================================
 * Nhóm 2: Quản lý Người dùng & Tương tác
 ==================================================== */
-- 10. Bảng USERS (Người dùng)
CREATE TABLE [USERS] (
  [USER_ID] INT PRIMARY KEY IDENTITY(1,1),
  [FIRST_NAME] NVARCHAR(100) NOT NULL,   -- Tên
  [LAST_NAME] NVARCHAR(100) NOT NULL,    -- Họ
  [EMAIL] VARCHAR(255) NOT NULL UNIQUE,  -- Email (dùng để đăng nhập)
  [PHONE] VARCHAR(20),                   -- Số điện thoại
  [PASSWORD] VARCHAR(255) NOT NULL,      -- Mật khẩu (đã băm)
  [ADDRESS] NVARCHAR(255),               -- Địa chỉ mặc định
  [ROLE] VARCHAR(50) DEFAULT 'customer', -- Vai trò (ví dụ: customer, admin, staff)
  [STATUS] VARCHAR(50) DEFAULT 'active', -- Trạng thái (ví dụ: active, inactive)
  [CREATED_AT] DATETIME DEFAULT GETDATE() -- Ngày đăng ký
);

-- 11. Bảng PRODUCT_REVIEWS (Đánh giá sản phẩm)
CREATE TABLE [PRODUCT_REVIEWS] (
  [REVIEW_ID] INT PRIMARY KEY IDENTITY(1,1),
  [PRODUCT_ID] INT NOT NULL,         -- Khóa ngoại tới PRODUCTS
  [USER_ID] INT,                     -- Khóa ngoại tới USERS
  [RATING] INT NOT NULL,             -- Điểm sao (từ 1 đến 5)
  [COMMENT] NVARCHAR(MAX),           -- Nội dung bình luận
  [REVIEW_NAME] NVARCHAR(255),       -- Tên người review (nếu không đăng nhập)
  [REVIEW_EMAIL] VARCHAR(255),       -- Email người review (nếu không đăng nhập)
  [CREATED_AT] DATETIME DEFAULT GETDATE(),
  FOREIGN KEY ([PRODUCT_ID]) REFERENCES [PRODUCTS] ([PRODUCT_ID]) ON DELETE CASCADE,
  FOREIGN KEY ([USER_ID]) REFERENCES [USERS] ([USER_ID]) ON DELETE SET NULL
);

-- 12. Bảng WISHLIST (Danh sách yêu thích)
CREATE TABLE [WISHLIST] (
  [WISHLIST_ID] INT PRIMARY KEY IDENTITY(1,1),
  [USER_ID] INT NOT NULL,    -- Khóa ngoại tới USERS
  [PRODUCT_ID] INT NOT NULL, -- Khóa ngoại tới PRODUCTS
  UNIQUE([USER_ID], [PRODUCT_ID]),
  FOREIGN KEY ([USER_ID]) REFERENCES [USERS] ([USER_ID]) ON DELETE CASCADE,
  FOREIGN KEY ([PRODUCT_ID]) REFERENCES [PRODUCTS] ([PRODUCT_ID]) ON DELETE CASCADE
);

/* ====================================================
 * Nhóm 3: Quản lý Bán hàng & Thanh toán
 ==================================================== */
-- 13. Bảng CART (Giỏ hàng)
CREATE TABLE [CART] (
  [CART_ID] INT PRIMARY KEY IDENTITY(1,1),
  [USER_ID] INT UNIQUE,    -- Khóa ngoại tới USERS (mỗi user 1 giỏ hàng)
  [CREATED_AT] DATETIME DEFAULT GETDATE(),
  FOREIGN KEY ([USER_ID]) REFERENCES [USERS] ([USER_ID]) ON DELETE CASCADE
);

-- 14. Bảng CART_ITEMS (Chi tiết giỏ hàng)
CREATE TABLE [CART_ITEMS] (
  [CART_ID] INT NOT NULL,          -- Khóa ngoại tới CART
  [VARIANT_ID] INT NOT NULL,       -- Khóa ngoại tới PRODUCT_VARIANTS
  [QUANTITY] INT NOT NULL,         -- Số lượng
  [UNIT_PRICE] DECIMAL(10,2),      -- Giá tại thời điểm thêm vào giỏ
  PRIMARY KEY ([CART_ID], [VARIANT_ID]),
  FOREIGN KEY ([CART_ID]) REFERENCES [CART] ([CART_ID]) ON DELETE CASCADE,
  FOREIGN KEY ([VARIANT_ID]) REFERENCES [PRODUCT_VARIANTS] ([VARIANT_ID]) ON DELETE CASCADE
);

-- 15. Bảng COUPONS (Mã giảm giá)
CREATE TABLE [COUPONS] (
  [COUPON_ID] INT PRIMARY KEY IDENTITY(1,1),
  [COUPON_CODE] VARCHAR(50) NOT NULL UNIQUE, -- Mã coupon (ví dụ: SALE10)
  [DISCOUNT_TYPE] VARCHAR(20),               -- Loại giảm (ví dụ: percentage, fixed)
  [DISCOUNT_VALUE] DECIMAL(10,2),            -- Giá trị giảm
  [EXPIRY_DATE] DATETIME,                    -- Ngày hết hạn
  [IS_ACTIVE] BIT DEFAULT 1                  -- Đang hoạt động hay không
);

-- 16. Bảng ORDERS (Đơn hàng)
CREATE TABLE [ORDERS] (
  [ORDER_ID] INT PRIMARY KEY IDENTITY(1,1),
  [USER_ID] INT,                         -- Khóa ngoại tới USERS
  [COUPON_ID] INT NULL DEFAULT NULL,     -- Khóa ngoại tới COUPONS
  [ORDER_DATE] DATETIME DEFAULT GETDATE(), -- Ngày đặt hàng
  [STATUS] VARCHAR(50),                  -- Trạng thái
  [PAYMENT_METHOD] VARCHAR(100),         -- Phương thức thanh toán
  [SHIPPING_ADDRESS] NVARCHAR(255),      -- Địa chỉ giao hàng
  [BILLING_NAME] NVARCHAR(255),          -- Tên trên hóa đơn
  [BILLING_PHONE] VARCHAR(20),           -- SĐT trên hóa đơn
  [BILLING_EMAIL] VARCHAR(255),          -- Email trên hóa đơn
  [ORDER_NOTES] NVARCHAR(MAX),           -- Ghi chú của khách hàng
  [DISCOUNT_AMOUNT] DECIMAL(10,2) DEFAULT 0.0, -- Số tiền đã giảm
  
  FOREIGN KEY ([USER_ID]) REFERENCES [USERS] ([USER_ID]) ON DELETE SET NULL,
  FOREIGN KEY ([COUPON_ID]) REFERENCES [COUPONS] ([COUPON_ID]) ON DELETE SET NULL
);

-- 17. Bảng ORDER_ITEMS (Chi tiết đơn hàng)
CREATE TABLE [ORDER_ITEMS] (
  [ORDER_ID] INT NOT NULL,         -- Khóa ngoại tới ORDERS
  [VARIANT_ID] INT NOT NULL,       -- Khóa ngoại tới PRODUCT_VARIANTS
  [QUANTITY] INT,                  -- Số lượng
  [UNIT_PRICE] DECIMAL(10,2),      -- Giá tại thời điểm mua
  PRIMARY KEY ([ORDER_ID], [VARIANT_ID]),
  FOREIGN KEY ([ORDER_ID]) REFERENCES [ORDERS] ([ORDER_ID]) ON DELETE CASCADE,
  FOREIGN KEY ([VARIANT_ID]) REFERENCES [PRODUCT_VARIANTS] ([VARIANT_ID]) ON DELETE NO ACTION
);

/* ====================================================
 * Nhóm 4: Quản lý Nội dung (CMS)
 ==================================================== */
-- 18. Bảng BANNERS (Quản lý Banner/Slider) 
CREATE TABLE [BANNERS] (
  [BANNER_ID] INT PRIMARY KEY IDENTITY(1,1),
  [TITLE] NVARCHAR(255) NULL,          -- Tiêu đề
  [SUBTITLE] NVARCHAR(255) NULL,       -- Tiêu đề phụ
  [IMAGE_URL] VARCHAR(255) NOT NULL,   -- Đường dẫn ảnh banner
  [LINK_URL] VARCHAR(255) NULL,        -- Link khi click vào banner
  [CATEGORY_ID] INT NULL DEFAULT NULL, -- Liên kết tới danh mục cụ thể
  [POSITION] VARCHAR(100) NOT NULL,    -- Vị trí hiển thị
  [DISPLAY_ORDER] INT DEFAULT 0,       -- Thứ tự hiển thị
  [IS_ACTIVE] BIT DEFAULT 1,           -- 1 = Hiển thị, 0 = Ẩn
  [CREATED_AT] DATETIME DEFAULT GETDATE(),
  [UPDATED_AT] DATETIME DEFAULT GETDATE(), 

  FOREIGN KEY ([CATEGORY_ID]) REFERENCES [CATEGORIES] ([CATEGORY_ID]) ON DELETE SET NULL
);
GO

CREATE TRIGGER [trg_Banners_UpdateAt]
ON [BANNERS]
AFTER UPDATE
AS
BEGIN
    -- Nếu người ta tự update cột UPDATED_AT thì thôi, không đụng vào nữa
    IF UPDATE(UPDATED_AT)
        RETURN;

    -- Cập nhật UPDATED_AT cho những hàng vừa bị thay đổi
    UPDATE B
    SET UPDATED_AT = GETDATE()
    FROM [BANNERS] AS B
    INNER JOIN inserted AS i ON B.BANNER_ID = i.BANNER_ID;
END;
GO

/* ====================================================
 * Nhóm 5: Quản lý Liên hệ & Cài đặt
==================================================== */

-- 19. Bảng CONTACTS (Tin nhắn liên hệ)
CREATE TABLE [CONTACTS] (
  [CONTACT_ID] INT PRIMARY KEY IDENTITY(1,1),
  [USER_ID] INT NULL,                     -- Khóa ngoại tới USERS (nếu người gửi đã đăng nhập)
  [NAME] NVARCHAR(255) NOT NULL,          -- Tên người gửi
  [EMAIL] VARCHAR(255) NOT NULL,          -- Email người gửi
  [MESSAGE] NVARCHAR(MAX) NOT NULL,       -- Nội dung tin nhắn
  [STATUS] NVARCHAR(50) DEFAULT 'new',    -- Trạng thái (ví dụ: 'new', 'read', 'replied')
  [CREATED_AT] DATETIME DEFAULT GETDATE(),-- Ngày gửi
  
  FOREIGN KEY ([USER_ID]) REFERENCES [USERS] ([USER_ID]) ON DELETE SET NULL
);
