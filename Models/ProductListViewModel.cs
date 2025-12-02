using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MaleFashion.Models
{
    public class ProductListViewModel
    {
        public IEnumerable<ProductViewModel> Products { get; set; }
        public SidebarViewModel Sidebar { get; set; }
    }
}