using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationMVCShoes.Models;

namespace WebApplicationMVCShoes.Controllers
{
    public class ProductCartController : Controller
    {
        private readonly ShoesContext db;
        public ProductCartController(ShoesContext context) { db = context; }

        // GET: страница просмотра выбранного товара
        [HttpGet]
        public async Task<IActionResult> Index(int id, int? size, int? qnt, decimal? price)
        {
            var product = await db.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Subcategory).ThenInclude(s => s.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            var sizes = await db.StockItems
                .Include(s => s.Size)
                .Where(s => s.ProductId == id && s.Quantity > 0 && s.Size != null)
                .OrderBy(s => s.Size.Value)
                .ToListAsync();

            int? selectedStockId = size;
            if (selectedStockId == null && sizes.Any())
                selectedStockId = sizes[0].Id;

            //Проверяем, был ли заказ в прошлом месяце
            var prevStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
            var curStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            bool hasOrders = await db.OrderItems.Include(oi => oi.Order)
                .AnyAsync(oi => oi.StockItem.ProductId == id
                             && oi.Order.OrderDate.CompareTo(prevStart.ToString("yyyy-MM-dd")) >= 0
                             && oi.Order.OrderDate.CompareTo(curStart.ToString("yyyy-MM-dd")) < 0);

            decimal finalPrice = price ?? (hasOrders ? (decimal)product.Price : (decimal)product.Price * 0.75m);

            var vm = new ProductCardVm
            {
                Product = product,
                Sizes = sizes,
                SelectedStockId = selectedStockId,
                SelectedQuantity = qnt ?? 1,
                Price = finalPrice
            };

            return View(vm);
        }

        // POST: сохранение заказа
        [HttpPost]
        public async Task<ActionResult> AddToOrder(int productId, int stockItemId, int quantity)
        {
            //Проверка авторизации
            var userFio = HttpContext.Session.GetString("UserFIO");
            if (string.IsNullOrEmpty(userFio))
            {
                return RedirectToAction("Index", "User");
            }

            var user = await db.Users.FirstOrDefaultAsync(u => (u.LastName + " " + u.FirstName + " " + u.MiddleName) == userFio);
            if (user == null) return RedirectToAction("Index", "User");

            //Проверка остатка
            var stockItem = await db.StockItems
                .Include(si => si.Size)
                .FirstOrDefaultAsync(si => si.Id == stockItemId);

            if (stockItem == null || stockItem.Quantity < quantity)
            {
                TempData["Error"] = "Недостаточно товара на складе!";
                return RedirectToAction("Index", new { id = productId });
            }

            //Создание заказа
            var order = new Order
            {
                OrderDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                UserId = user.Id
            };
            db.Orders.Add(order);
            await db.SaveChangesAsync();

            //Добавление позиции
            var product = await db.Products.FindAsync(productId);
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                StockItemId = stockItem.Id,
                Quantity = quantity,
                UnitPrice = (double)((decimal)product.Price * 0.75m)
            };
            db.OrderItems.Add(orderItem);

            //Уменьшение количества
            stockItem.Quantity -= quantity;
            await db.SaveChangesAsync();

            TempData["Message"] = $"Добавлено: {product.Name}, размер {stockItem.Size.Value}, {quantity} пар";
            return RedirectToAction("Index", "Product");
        }
    
            // GET: страница просмотра заказов пользователя
        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            var userFio = HttpContext.Session.GetString("UserFIO");
            if (string.IsNullOrEmpty(userFio)) return RedirectToAction("Index", "User");

            // Находим пользователя по ФИО
            var user = await db.Users.FirstOrDefaultAsync(u => (u.LastName + " " + u.FirstName + " " + u.MiddleName) == userFio);

            if (user == null) return RedirectToAction("Index", "User");

            // Берем заказы этого пользователя
            var orders = await db.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.StockItem)
                    .ThenInclude(si => si.Product)
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.Id)
                .ToListAsync();

            return View(orders);
        }
    }
}