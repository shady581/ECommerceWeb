using Microsoft.EntityFrameworkCore;

namespace ECommerce
{
    //[PrimaryKey(nameof(ProductId), nameof(SubImg))]
    public class ProductSubImg
    {
        public int ProductId { get; set; }
        public string SubImg { get; set; } = string.Empty;
    }
}
