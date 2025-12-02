using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MaleFashion.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
        public int Rating { get; set; }
        public bool IsNew { get; set; }
        public bool IsSale { get; set; }

        // Thêm các trường cho trang Details
        public string Description { get; set; }
        public List<string> Gallery { get; set; }
    }
}