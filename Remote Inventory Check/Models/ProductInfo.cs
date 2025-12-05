namespace Remote_Inventory_Check.Models
{
    public class ProductInfo
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Status => Quantity > 0 ? "Con hang" : "Het hang";
    }
}
