using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020135.DataLayers.Interfaces;
using SV22T1020135.Models.Common;
using SV22T1020135.Models.Sales;
using System.Data;

namespace SV22T1020135.DataLayers.SQLServer
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region ===== ORDERS =====

        public async Task<int> AddAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                INSERT INTO Orders (CustomerID, OrderTime, DeliveryProvince, DeliveryAddress, EmployeeID, Status)
                VALUES (@CustomerID, @OrderTime, @DeliveryProvince, @DeliveryAddress, @EmployeeID, @Status);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                UPDATE Orders
                SET CustomerID = @CustomerID,
                    OrderTime = @OrderTime,
                    DeliveryProvince = @DeliveryProvince,
                    DeliveryAddress = @DeliveryAddress,
                    EmployeeID = @EmployeeID,
                    AcceptTime = @AcceptTime,
                    ShipperID = @ShipperID,
                    ShippedTime = @ShippedTime,
                    FinishedTime = @FinishedTime,
                    Status = @Status
                WHERE OrderID = @OrderID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                DELETE FROM OrderDetails WHERE OrderID = @OrderID;
                DELETE FROM Orders WHERE OrderID = @OrderID;";

            return await connection.ExecuteAsync(sql, new { OrderID = orderID }) > 0;
        }

        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT 
                    o.*,
                    c.CustomerName,
                    e.FullName AS EmployeeName,
                    s.ShipperName
                FROM Orders o
                LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                WHERE o.OrderID = @OrderID";

            return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new { OrderID = orderID });
        }

        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            string search = $"%{input.SearchValue ?? ""}%";

            string countSql = @"
                SELECT COUNT(*)
                FROM Orders o
                LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                WHERE (@Search = '%%' OR c.CustomerName LIKE @Search)
                  AND (@Status = 0 OR o.Status = @Status)";

            int count = await connection.ExecuteScalarAsync<int>(countSql, new
            {
                Search = search,
                Status = (int)input.Status
            });

            var result = new PagedResult<OrderViewInfo>
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = count,
                DataItems = new List<OrderViewInfo>()
            };

            if (count == 0) return result;

            string dataSql = @"
                SELECT 
                    o.*,
                    c.CustomerName,
                    e.FullName AS EmployeeName,
                    s.ShipperName
                FROM Orders o
                LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
                LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
                WHERE (@Search = '%%' OR c.CustomerName LIKE @Search)
                  AND (@Status = 0 OR o.Status = @Status)
                ORDER BY o.OrderTime DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<OrderViewInfo>(dataSql, new
            {
                Search = search,
                Status = (int)input.Status,
                Offset = input.Offset,
                PageSize = input.PageSize
            });

            result.DataItems = data.ToList();
            return result;
        }

        #endregion

        #region ===== ORDER STATUS =====

        public async Task<bool> AcceptAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                "UPDATE Orders SET Status = 2, AcceptTime = GETDATE() WHERE OrderID = @OrderID",
                new { OrderID = orderID }) > 0;
        }

        public async Task<bool> ShipAsync(int orderID, int shipperID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                @"UPDATE Orders 
                  SET Status = 3, ShipperID = @ShipperID, ShippedTime = GETDATE()
                  WHERE OrderID = @OrderID",
                new { OrderID = orderID, ShipperID = shipperID }) > 0;
        }

        public async Task<bool> FinishAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                "UPDATE Orders SET Status = 4, FinishedTime = GETDATE() WHERE OrderID = @OrderID",
                new { OrderID = orderID }) > 0;
        }

        public async Task<bool> CancelAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                "UPDATE Orders SET Status = -1 WHERE OrderID = @OrderID",
                new { OrderID = orderID }) > 0;
        }

        public async Task<bool> RejectAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                "UPDATE Orders SET Status = -2 WHERE OrderID = @OrderID",
                new { OrderID = orderID }) > 0;
        }

        #endregion

        #region ===== ORDER DETAILS =====

        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT od.*, p.ProductName, p.Unit
                FROM OrderDetails od
                JOIN Products p ON od.ProductID = p.ProductID
                WHERE od.OrderID = @OrderID";

            return (await connection.QueryAsync<OrderDetailViewInfo>(sql, new { OrderID = orderID })).ToList();
        }

        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT od.*, p.ProductName, p.Unit
                FROM OrderDetails od
                JOIN Products p ON od.ProductID = p.ProductID
                WHERE od.OrderID = @OrderID AND od.ProductID = @ProductID";

            return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(sql, new
            {
                OrderID = orderID,
                ProductID = productID
            });
        }

        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                INSERT INTO OrderDetails (OrderID, ProductID, Quantity, SalePrice)
                VALUES (@OrderID, @ProductID, @Quantity, @SalePrice)";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                UPDATE OrderDetails
                SET Quantity = @Quantity,
                    SalePrice = @SalePrice
                WHERE OrderID = @OrderID AND ProductID = @ProductID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                DELETE FROM OrderDetails
                WHERE OrderID = @OrderID AND ProductID = @ProductID";

            return await connection.ExecuteAsync(sql, new
            {
                OrderID = orderID,
                ProductID = productID
            }) > 0;
        }

        #endregion

        #region ===== SAVE ORDER (FIX LỖI DB) =====

        public async Task<int> SaveOrderAsync(Order data, IEnumerable<OrderDetail> details)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // ===== VALIDATE =====
                if (data.CustomerID <= 0)
                    throw new Exception("CustomerID không hợp lệ");

                if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
                    throw new Exception("Địa chỉ giao hàng trống");

                if (details == null || !details.Any())
                    throw new Exception("Giỏ hàng rỗng");

                // ===== INSERT ORDER =====
                string sqlOrder = @"
                    INSERT INTO Orders (CustomerID, OrderTime, DeliveryProvince, DeliveryAddress, EmployeeID, Status)
                    VALUES (@CustomerID, @OrderTime, @DeliveryProvince, @DeliveryAddress, @EmployeeID, @Status);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int orderID = await connection.ExecuteScalarAsync<int>(sqlOrder, new
                {
                    CustomerID = data.CustomerID,
                    OrderTime = data.OrderTime,
                    DeliveryProvince = data.DeliveryProvince ?? "",
                    DeliveryAddress = data.DeliveryAddress ?? "",
                    EmployeeID = data.EmployeeID,
                    Status = (int)data.Status
                }, transaction);

                if (orderID <= 0)
                    throw new Exception("Không tạo được OrderID");

                // ===== INSERT DETAILS =====
                string sqlDetail = @"
                    INSERT INTO OrderDetails (OrderID, ProductID, Quantity, SalePrice)
                    VALUES (@OrderID, @ProductID, @Quantity, @SalePrice)";

                foreach (var item in details)
                {
                    if (item.ProductID <= 0)
                        throw new Exception("ProductID không hợp lệ");

                    if (item.Quantity <= 0)
                        throw new Exception("Số lượng phải > 0");

                    if (item.SalePrice <= 0)
                        throw new Exception("Giá bán phải > 0");

                    await connection.ExecuteAsync(sqlDetail, new
                    {
                        OrderID = orderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    }, transaction);
                }

                await transaction.CommitAsync();
                return orderID;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                Console.WriteLine("========== SAVE ORDER ERROR ==========");
                Console.WriteLine(ex.Message);

                throw; // QUAN TRỌNG
            }
        }

        #endregion
    }
}