using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Controllers
{
    public class ProductController : Controller
    {
        private readonly ShoesContext db;
        public ProductController(ShoesContext context) { db = context; }

      
        public async Task<List<ProductCart>> GetCatalogAsync(DateTime calcDate, string category, string subcategory, string sort, string search)
        {
            //Вычисляем даты прошлого месяца
            var prevStart = new DateTime(calcDate.Year, calcDate.Month, 1).AddMonths(-1);
            var curStart = new DateTime(calcDate.Year, calcDate.Month, 1);

            //Получаем список ID товаров, которые заказывали в прошлом месяце
            var orderedLastMonthIds = await db.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.StockItem)
                .Where(oi => oi.Order.OrderDate.CompareTo(prevStart.ToString("yyyy-MM-dd")) >= 0
                          && oi.Order.OrderDate.CompareTo(curStart.ToString("yyyy-MM-dd")) < 0)
                .Select(oi => oi.StockItem.ProductId)
                .Distinct()
                .ToListAsync();

            var orderedSet = orderedLastMonthIds.ToHashSet();

            //Загружаем товары
            var products = await db.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Subcategory).ThenInclude(s => s.Category)
                .Include(p => p.StockItems)
                .ToListAsync();

            //Формируем модель
            var data = products.Select(p => {
                int totalStock = p.StockItems.Sum(si => si.Quantity);

                // проверка скидки
                bool hasDiscount = !orderedSet.Contains(p.Id);

                decimal finalPrice = hasDiscount
                    ? Math.Round((decimal)p.Price * 0.75m, 2)
                    : (decimal)p.Price;

                return new ProductCart
                {
                    Id = p.Id,
                    Category = p.Subcategory.Category.Name,
                    Subcategory = p.Subcategory.Name,
                    Name = p.Name,
                    Image = p.Image ?? "",
                    Production = p.Manufacturer.Name,
                    Description = p.Description ?? "",
                    Composition = p.Composition ?? "",
                    BasePrice = (decimal)p.Price,
                    FinalPrice = finalPrice,
                    HasDiscount = hasDiscount,
                    TotalQuantity = totalStock
                };
            }).ToList();

            //Фильтры
            if (!string.IsNullOrWhiteSpace(category))
            {
                data = data.Where(p => p.Category == category).ToList();
                ViewBag.SelectedCategory = category;
            }
            else ViewBag.SelectedCategory = "Все категории";

            if (!string.IsNullOrWhiteSpace(subcategory))
            {
                data = data.Where(p => p.Subcategory == subcategory).ToList();
                ViewBag.SelectedSubcategory = subcategory;
            }
            else ViewBag.SelectedSubcategory = "Все подкатегории";

            switch (sort)
            {
                case "Цена ↑":
                    data = data.OrderBy(p => p.FinalPrice).ToList();
                    ViewBag.SelectedSort = "Цена ↑";
                    break;
                case "Цена ↓":
                    data = data.OrderByDescending(p => p.FinalPrice).ToList();
                    ViewBag.SelectedSort = "Цена ↓";
                    break;
                default:
                    ViewBag.SelectedSort = "Без сортировки"; break;
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                data = data.Where(p =>
                    (p.Name ?? "").IndexOf(s, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.Description ?? "").IndexOf(s, System.StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            //Данные для выпадающих списков
            ViewBag.Category = await db.Categories.ToListAsync();
            ViewBag.Subcategory = await db.Subcategories.GroupBy(s => s.Name).Select(g => g.First()).ToListAsync();
            ViewBag.Sort = new List<string> { "Без сортировки", "Цена ↑", "Цена ↓" };
            ViewBag.Search = search;

            return data;
        }

        // GET: ProductController
        public async Task<IActionResult> Index(string category, string subcategory, string sort, string search)
        {
            return View(await GetCatalogAsync(DateTime.Today, category, subcategory, sort, search));
        }

       
    }
}