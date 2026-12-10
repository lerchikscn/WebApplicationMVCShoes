namespace WebApplicationMVCShoes.Models
{
    public class ProductCart
    {
        public int Id { get; set; }
        public string Category { get; set; } = null!;
        public string Subcategory { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string Production { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Composition { get; set; } = null!;

        public decimal? BasePrice { get; set; } // цена без скидки
        public decimal? FinalPrice { get; set; } // цена со скидкой
        public bool HasDiscount { get; set; } // для зачёркивания старой цены

        public int? TotalQuantity { get; set; } // общее количество по всем размерам

        // Статус количества пар
        public string QuantityStatus => TotalQuantity > 5 ? "много" : "мало";
    }
}