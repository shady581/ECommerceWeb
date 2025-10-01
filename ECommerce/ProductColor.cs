using Microsoft.EntityFrameworkCore;

namespace ECommerce
{
   // [PrimaryKey(nameof(ProductId), nameof(Color))]
    public class ProductColor
    {
        public int ProductId { get; set; }
        public string Color { get; set; } = string.Empty;
    }
}
