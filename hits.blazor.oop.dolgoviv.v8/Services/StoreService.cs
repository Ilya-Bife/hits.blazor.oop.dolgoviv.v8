using System.Security.Claims;
using hits.blazor.oop.dolgoviv.v8.Data;
using hits.blazor.oop.dolgoviv.v8.Models;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.oop.dolgoviv.v8.Services;

public class StoreService
{
    private readonly ApplicationDbContext _db;
    private readonly List<Category> _categories = new List<Category>();
    private readonly List<Product> _products = new List<Product>();
    private readonly List<CartItem> _cart = new List<CartItem>();
    private readonly List<string> _allSizes = new List<string>();
    private int _nextProductId = 1;

    public StoreService(ApplicationDbContext db)
    {
        _db = db;
        SeedData();
    }

    private decimal GetPriceForSize(decimal basePrice, string size)
    {
        if (size == "XS")
        {
            return basePrice - 200m;
        }
        if (size == "S")
        {
            return basePrice;
        }
        if (size == "M")
        {
            return basePrice + 250m;
        }
        if (size == "L")
        {
            return basePrice + 500m;
        }
        if (size == "XL")
        {
            return basePrice + 800m;
        }
        if (size == "XXL")
        {
            return basePrice + 1150m;
        }
        return basePrice;
    }

    private void AddProductVariants(string name, Category category, decimal basePrice, string[] sizes)
    {
        foreach (string size in sizes)
        {
            _products.Add(new Product
            {
                Id = _nextProductId++,
                Name = name,
                Size = size,
                Price = GetPriceForSize(basePrice, size),
                CategoryId = category.Id,
                Category = category
            });
        }
    }

    private void SeedData()
    {
        _allSizes.Clear();
        _allSizes.Add("XS");
        _allSizes.Add("S");
        _allSizes.Add("M");
        _allSizes.Add("L");
        _allSizes.Add("XL");
        _allSizes.Add("XXL");

        Category outerwear = new Category { Id = 1, Name = "Верхняя одежда" };
        Category hoodies = new Category { Id = 2, Name = "Худи и свитшоты" };
        Category tees = new Category { Id = 3, Name = "Футболки" };
        Category pants = new Category { Id = 4, Name = "Брюки и джинсы" };
        Category shirts = new Category { Id = 5, Name = "Рубашки и лонгсливы" };

        _categories.Add(outerwear);
        _categories.Add(hoodies);
        _categories.Add(tees);
        _categories.Add(pants);
        _categories.Add(shirts);

        AddProductVariants("Куртка-бомбер", outerwear, 5200m, new string[] { "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Парка демисезонная", outerwear, 6900m, new string[] { "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Худи базовое", hoodies, 3000m, new string[] { "XS", "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Свитшот на молнии", hoodies, 3400m, new string[] { "XS", "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Футболка оверсайз", tees, 1400m, new string[] { "XS", "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Футболка с принтом", tees, 1700m, new string[] { "XS", "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Джинсы прямые", pants, 3700m, new string[] { "XS", "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Брюки карго", pants, 4100m, new string[] { "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Рубашка фланелевая", shirts, 2700m, new string[] { "S", "M", "L", "XL", "XXL" });
        AddProductVariants("Лонгслив в полоску", shirts, 1950m, new string[] { "XS", "S", "M", "L", "XL", "XXL" });
    }

    public List<Category> GetCategories()
    {
        return _categories;
    }

    public List<string> GetAllSizes()
    {
        return _allSizes;
    }

    public List<CartItem> GetCart()
    {
        return _cart;
    }

    public List<Product> SearchProducts(string query, int categoryId, string sizeFilter, bool sortDescending)
    {
        List<Product> result = new List<Product>();
        string normalized = (query ?? string.Empty).Trim().ToLowerInvariant();
        string normalizedSize = (sizeFilter ?? string.Empty).Trim();

        foreach (Product product in _products)
        {
            if (categoryId > 0 && product.CategoryId != categoryId)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(normalizedSize) && !string.Equals(product.Size, normalizedSize, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!string.IsNullOrEmpty(normalized))
            {
                bool byName = product.Name.ToLowerInvariant().Contains(normalized);
                bool bySize = product.Size.ToLowerInvariant().Contains(normalized);
                if (!byName && !bySize)
                {
                    continue;
                }
            }

            result.Add(product);
        }

        for (int i = 0; i < result.Count - 1; i++)
        {
            for (int j = 0; j < result.Count - 1 - i; j++)
            {
                bool shouldSwap = false;
                if (sortDescending)
                {
                    if (result[j].Price < result[j + 1].Price)
                    {
                        shouldSwap = true;
                    }
                }
                else
                {
                    if (result[j].Price > result[j + 1].Price)
                    {
                        shouldSwap = true;
                    }
                }

                if (shouldSwap)
                {
                    Product temp = result[j];
                    result[j] = result[j + 1];
                    result[j + 1] = temp;
                }
            }
        }

        return result;
    }

    public void AddToCart(Product product)
    {
        foreach (CartItem item in _cart)
        {
            if (item.Product.Id == product.Id)
            {
                item.Quantity += 1;
                return;
            }
        }

        _cart.Add(new CartItem
        {
            Product = product,
            Quantity = 1
        });
    }

    public void ChangeQuantity(int productId, int delta)
    {
        for (int i = _cart.Count - 1; i >= 0; i--)
        {
            if (_cart[i].Product.Id == productId)
            {
                _cart[i].Quantity += delta;
                if (_cart[i].Quantity <= 0)
                {
                    _cart.RemoveAt(i);
                }
                return;
            }
        }
    }

    public decimal GetCartTotal()
    {
        decimal total = 0;
        foreach (CartItem item in _cart)
        {
            total += item.Subtotal;
        }
        return total;
    }

    public async Task<Order?> CreateOrderAsync(ClaimsPrincipal user, string customerName)
    {
        if (_cart.Count == 0)
        {
            return null;
        }

        string userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        string userEmail = user.FindFirstValue(ClaimTypes.Email) ?? user.Identity?.Name ?? string.Empty;
        string name = string.IsNullOrWhiteSpace(customerName) ? "Покупатель" : customerName.Trim();

        List<Order> existingOrders = await _db.Orders.ToListAsync();
        int userOrderCount = 0;
        foreach (Order existing in existingOrders)
        {
            if (existing.UserId == userId)
            {
                userOrderCount += 1;
            }
        }

        decimal total = GetCartTotal();

        Order order = new Order
        {
            UserOrderNumber = userOrderCount + 1,
            UserId = userId,
            UserEmail = userEmail,
            CustomerName = name,
            CreatedAt = DateTime.Now,
            Status = OrderStatus.New,
            TotalAmount = total
        };

        foreach (CartItem cartItem in _cart)
        {
            order.Items.Add(new OrderItem
            {
                ProductName = cartItem.Product.Name,
                Size = cartItem.Product.Size,
                UnitPrice = cartItem.Product.Price,
                Quantity = cartItem.Quantity
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        _cart.Clear();
        return order;
    }

    public async Task<List<Order>> GetOrdersForUserAsync(ClaimsPrincipal user)
    {
        string userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        List<Order> allOrders = await _db.Orders.ToListAsync();
        List<OrderItem> allItems = await _db.OrderItems.ToListAsync();

        List<Order> result = new List<Order>();
        int index = 1;

        foreach (Order order in allOrders)
        {
            if (order.UserId != userId)
            {
                continue;
            }

            if (order.UserOrderNumber <= 0)
            {
                order.UserOrderNumber = index;
            }
            index += 1;

            order.Items = new List<OrderItem>();
            foreach (OrderItem item in allItems)
            {
                if (item.OrderId == order.Id)
                {
                    order.Items.Add(item);
                }
            }

            result.Add(order);
        }

        return result;
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        List<Order> allOrders = await _db.Orders.ToListAsync();
        List<OrderItem> allItems = await _db.OrderItems.ToListAsync();

        List<Order> result = new List<Order>();
        foreach (Order order in allOrders)
        {
            order.Items = new List<OrderItem>();
            foreach (OrderItem item in allItems)
            {
                if (item.OrderId == order.Id)
                {
                    order.Items.Add(item);
                }
            }

            result.Add(order);
        }

        result.Reverse();
        return result;
    }

    public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        List<Order> orders = await _db.Orders.ToListAsync();
        foreach (Order order in orders)
        {
            if (order.Id == orderId)
            {
                order.Status = status;
                await _db.SaveChangesAsync();
                return;
            }
        }
    }
}