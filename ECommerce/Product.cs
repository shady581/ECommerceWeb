namespace ECommerce
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Status { get; set; }
        public Decimal Price { get; set; }
        public Decimal Discount { get; set; }
        public int Quantity { get; set; }
        public double Rate { get; set; }
        public String MainImg { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

    }
}
