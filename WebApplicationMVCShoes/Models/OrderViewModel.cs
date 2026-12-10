using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Models
{
    public class OrderViewModel
    {
        public Product Product { get; set; } = null!;
        public string ManufacturerName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public string SubcategoryName { get; set; } = null!;
        public int TotalStock { get; set; }
        public double FinalPrice { get; set; }

        public List<StockItem> AvailableStockItems { get; set; } = new List<StockItem>();
    }
}