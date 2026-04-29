namespace SV22T1020135.Shop.Models.Order;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public DateTime OrderTime { get; set; } = DateTime.Now;
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public List<OrderItem> Items { get; set; } = new();
    public decimal Total => Items.Sum(x => x.Total);
}
