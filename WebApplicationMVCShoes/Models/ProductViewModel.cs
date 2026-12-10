namespace WebApplicationMVCShoes.Models
{
    public class ProductViewModel
    {
        public Product Product { get; set; } = null!;
        public string ManufacturerName { get; set; } = null!;
        public int TotalStock { get; set; }
        public double FinalPrice { get; set; }
    }
}