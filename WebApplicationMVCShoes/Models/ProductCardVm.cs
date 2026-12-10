namespace WebApplicationMVCShoes.Models
{
    public class ProductCardVm
    {
        public Product Product { get; set; } = null!;
        public List<StockItem> Sizes { get; set; } = new List<StockItem>();
        public decimal? Price { get; set; }
        public int? SelectedStockId { get; set; }
        public int? SelectedQuantity { get; set; }
    }
}