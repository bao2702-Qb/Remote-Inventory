using Microsoft.AspNetCore.Mvc;
using Remote_Inventory_Check.Models;

namespace Remote_Inventory_Check.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        // Du lieu mau cho kho hang
        private static readonly List<ProductInfo> _inventory =
        [
            new ProductInfo { 
                Code = "SP001", 
                Name = "Laptop Dell XPS 13", 
                Quantity = 15,
                ImageUrl = "https://images.unsplash.com/photo-1593642632823-8f785ba67e45?w=400&h=400&fit=crop"
            },
            new ProductInfo { 
                Code = "SP002", 
                Name = "Chuot Logitech MX Master 3", 
                Quantity = 42,
                ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=400&h=400&fit=crop"
            },
            new ProductInfo { 
                Code = "SP003", 
                Name = "Ban phim co Keychron K2", 
                Quantity = 0,
                ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=400&h=400&fit=crop"
            },
            new ProductInfo { 
                Code = "SP004", 
                Name = "Man hinh LG UltraWide 34\"", 
                Quantity = 8,
                ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=400&h=400&fit=crop"
            },
            new ProductInfo { 
                Code = "SP005", 
                Name = "Tai nghe Sony WH-1000XM5", 
                Quantity = 23,
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&h=400&fit=crop"
            },
            new ProductInfo { 
                Code = "SP006", 
                Name = "Webcam Logitech C920", 
                Quantity = 0,
                ImageUrl = "https://images.unsplash.com/photo-1587826080692-f439cd0b70da?w=400&h=400&fit=crop"
            },
            new ProductInfo { 
                Code = "SP007", 
                Name = "USB Hub Anker 7-Port", 
                Quantity = 31,
                ImageUrl = "https://images.unsplash.com/photo-1625948515291-69613efd103f?w=400&h=400&fit=crop"
            }
        ];

        [HttpGet("{code}")]
        public ActionResult<ProductInfo> GetProduct(string code)
        {
            var product = _inventory.FirstOrDefault(p => 
                p.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

            if (product == null)
            {
                return NotFound(new { message = "Khong tim thay san pham" });
            }

            return Ok(product);
        }
    }
}
