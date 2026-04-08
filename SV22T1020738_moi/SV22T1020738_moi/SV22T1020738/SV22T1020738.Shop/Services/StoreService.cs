using Microsoft.EntityFrameworkCore;
using SV22T1020738.Shop.Data;
using SV22T1020738.Shop.Models.Account;
using SV22T1020738.Shop.Models.Catalog;
using SV22T1020738.Shop.Models.Cart;


namespace SV22T1020738.Shop.Services;

public class StoreService
{
    private readonly AppDbContext _db;

    public StoreService(AppDbContext db)
    {
        _db = db;
    }

    public List<Category> GetCategories()
        => _db.Categories.OrderBy(x => x.Name).ToList();

    public List<Product> GetProducts(ProductFilterModel? filter = null)
    {
        IQueryable<Product> query = _db.Products.Where(x => x.IsSelling);

        if (filter != null)
        {
            if (filter.CategoryId > 0)
                query = query.Where(x => x.CategoryId == filter.CategoryId);

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
                query = query.Where(x => x.Name.Contains(filter.Keyword));

            if (filter.MinPrice.HasValue)
                query = query.Where(x => x.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(x => x.Price <= filter.MaxPrice.Value);
        }

        return query.OrderBy(x => x.Name).ToList();
    }

    public Product? GetProduct(int id)
        => _db.Products.FirstOrDefault(x => x.Id == id);

    public CustomerAccount? Login(string userName, string password)
        => _db.CustomerAccounts.FirstOrDefault(x =>
            x.UserName == userName && x.Password == password);

    public bool UserNameExists(string userName)
        => _db.CustomerAccounts.Any(x => x.UserName == userName);

    public bool EmailExists(string email, int ignoreId = 0)
        => _db.CustomerAccounts.Any(x => x.Id != ignoreId && x.Email == email);

    public CustomerAccount Register(RegisterModel model)
    {
        var account = new CustomerAccount
        {
            UserName = model.UserName.Trim(),
            Password = model.Password,
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim(),
            Phone = model.Phone.Trim(),
            Address = model.Address.Trim()
        };

        _db.CustomerAccounts.Add(account);
        _db.SaveChanges();
        return account;
    }

    public CustomerAccount? GetAccount(int id)
        => _db.CustomerAccounts.FirstOrDefault(x => x.Id == id);

    public void UpdateProfile(ProfileModel model)
    {
        var account = _db.CustomerAccounts.First(x => x.Id == model.Id);
        account.FullName = model.FullName.Trim();
        account.Email = model.Email.Trim();
        account.Phone = model.Phone.Trim();
        account.Address = model.Address.Trim();
        _db.SaveChanges();
    }

    public bool ChangePassword(int id, string oldPassword, string newPassword)
    {
        var account = _db.CustomerAccounts.FirstOrDefault(x => x.Id == id && x.Password == oldPassword);
        if (account == null) return false;

        account.Password = newPassword;
        _db.SaveChanges();
        return true;
    }

    public List<SV22T1020738.Shop.Models.Cart.CartItem> GetCart(int customerId)
        => _db.CartItems
            .Where(x => x.CustomerId == customerId)
            .Select(x => new SV22T1020738.Shop.Models.Cart.CartItem
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Price = x.Price,
                Quantity = x.Quantity
            })
            .ToList();

    public void AddToCart(int customerId, int productId, int quantity = 1)
    {
        var product = GetProduct(productId);
        if (product == null) return;

        var item = _db.CartItems.FirstOrDefault(x => x.CustomerId == customerId && x.ProductId == productId);
        if (item == null)
        {
            _db.CartItems.Add(new CartItemEntity
            {
                CustomerId = customerId,
                ProductId = productId,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = quantity
            });
        }
        else
        {
            item.Quantity += quantity;
        }

        _db.SaveChanges();
    }

    public void UpdateCartItem(int customerId, int productId, int quantity)
    {
        var item = _db.CartItems.FirstOrDefault(x => x.CustomerId == customerId && x.ProductId == productId);
        if (item == null) return;

        if (quantity <= 0)
            _db.CartItems.Remove(item);
        else
            item.Quantity = quantity;

        _db.SaveChanges();
    }

    public void RemoveFromCart(int customerId, int productId)
    {
        var item = _db.CartItems.FirstOrDefault(x => x.CustomerId == customerId && x.ProductId == productId);
        if (item == null) return;

        _db.CartItems.Remove(item);
        _db.SaveChanges();
    }

    public void ClearCart(int customerId)
    {
        var items = _db.CartItems.Where(x => x.CustomerId == customerId).ToList();
        if (items.Count == 0) return;

        _db.CartItems.RemoveRange(items);
        _db.SaveChanges();
    }

    public bool PlaceOrder(int customerId, string receiverName, string phone, string province, string address, string note)
    {
        var cartItems = GetCart(customerId);
        if (cartItems.Count == 0) return false;

        var order = new SV22T1020738.Shop.Models.Order.Order
        {
            CustomerId = customerId,
            ReceiverName = receiverName.Trim(),
            Phone = phone.Trim(),
            Province = province.Trim(),
            Address = address.Trim(),
            Note = note?.Trim() ?? "",
            OrderTime = DateTime.Now,
            Status = SV22T1020738.Shop.Models.Order.OrderStatus.New,
            Items = cartItems.Select(x => new SV22T1020738.Shop.Models.Order.OrderItem
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                Price = x.Price,
                Quantity = x.Quantity
            }).ToList()
        };

        _db.Orders.Add(order);
        _db.SaveChanges();

        ClearCart(customerId);
        return true;
    }

    public List<SV22T1020738.Shop.Models.Order.Order> GetOrdersByCustomer(int customerId)
        => _db.Orders.Include(x => x.Items)
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.OrderTime)
            .ToList();

    public SV22T1020738.Shop.Models.Order.Order? GetOrder(int orderId, int customerId)
        => _db.Orders.Include(x => x.Items)
            .FirstOrDefault(x => x.Id == orderId && x.CustomerId == customerId);

    public static string GetStatusText(SV22T1020738.Shop.Models.Order.OrderStatus status) => status switch
    {
        SV22T1020738.Shop.Models.Order.OrderStatus.New => "Chờ xác nhận",
        SV22T1020738.Shop.Models.Order.OrderStatus.Accepted => "Đã xác nhận",
        SV22T1020738.Shop.Models.Order.OrderStatus.Shipping => "Đang giao hàng",
        SV22T1020738.Shop.Models.Order.OrderStatus.Completed => "Đã giao",
        SV22T1020738.Shop.Models.Order.OrderStatus.Cancelled => "Đã hủy",
        _ => "Không xác định"
    };
}