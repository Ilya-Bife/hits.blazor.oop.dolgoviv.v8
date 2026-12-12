namespace hits.blazor.oop.dolgoviv.v8.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Size { get; set; } = "M";
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}

public class CartItem
{
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }

    public decimal Subtotal
    {
        get
        {
            return Product.Price * Quantity;
        }
    }
}

public enum OrderStatus
{
    New,
    Processing,
    Completed,
    Cancelled
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public decimal LineTotal
    {
        get
        {
            return UnitPrice * Quantity;
        }
    }
}

public class Order
{
    public int Id { get; set; }
    public int UserOrderNumber { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public decimal TotalAmount { get; set; }
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    public decimal Total
    {
        get
        {
            if (TotalAmount > 0)
            {
                return TotalAmount;
            }

            decimal sum = 0;
            foreach (OrderItem item in Items)
            {
                sum += item.LineTotal;
            }
            return sum;
        }
    }
}