using System;
using System.Collections.Generic;

namespace WebApplicationMVCShoes.Models;

public partial class Size
{
    public int Id { get; set; }

    public double Value { get; set; }

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
