using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MaleFashion.Models
{
    public class SidebarViewModel
    {
        public List<CategoryItem> Categories { get; set; }
        public List<BrandItem> Brands { get; set; } // <--- Đổi từ List<string> thành List<BrandItem>
        public List<string> PriceRanges { get; set; }
        public List<string> Sizes { get; set; }
        public List<string> Colors { get; set; }
        public List<string> Tags { get; set; }
    }

    public class CategoryItem
    {
        public int Id { get; set; } // <--- Nhớ có ID
        public string Name { get; set; }
        public int Count { get; set; }
    }

    // Thêm class này vào
    public class BrandItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}