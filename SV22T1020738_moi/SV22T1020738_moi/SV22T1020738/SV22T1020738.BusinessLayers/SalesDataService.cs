using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SV22T1020738.DataLayers.Interfaces;
using SV22T1020738.DataLayers.SQLServer;
using SV22T1020738.Models.Common;
using SV22T1020738.Models.Sales;

namespace SV22T1020738.BusinessLayers
{
    public static class SalesDataService
    {
        private static readonly IOrderRepository orderDB;

        static SalesDataService()
        {
            orderDB = new OrderRepository(Configuration.ConnectionString);
        }

        #region ===== ORDERS =====

        public static async Task<PagedResult<OrderViewInfo>> ListOrdersAsync(OrderSearchInput input)
        {
            return await orderDB.ListAsync(input);
        }

        public static async Task<OrderViewInfo?> GetOrderAsync(int id)
        {
            return await orderDB.GetAsync(id);
        }

        public static async Task<int> AddOrderAsync(Order data)
        {
            return await orderDB.AddAsync(data);
        }

        public static async Task<bool> UpdateOrderAsync(Order data)
        {
            return await orderDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteOrderAsync(int id)
        {
            return await orderDB.DeleteAsync(id);
        }

        #endregion

        #region ===== ORDER STATUS =====

        public static async Task<bool> AcceptOrderAsync(int id)
        {
            return await orderDB.AcceptAsync(id);
        }

        public static async Task<bool> ShipOrderAsync(int id, int shipperID)
        {
            return await orderDB.ShipAsync(id, shipperID);
        }

        public static async Task<bool> FinishOrderAsync(int id)
        {
            return await orderDB.FinishAsync(id);
        }

        public static async Task<bool> CancelOrderAsync(int id)
        {
            return await orderDB.CancelAsync(id);
        }

        public static async Task<bool> RejectOrderAsync(int id)
        {
            return await orderDB.RejectAsync(id);
        }

        #endregion

        #region ===== ORDER DETAILS =====

        public static async Task<List<OrderDetailViewInfo>> ListOrderDetailsAsync(int orderId)
        {
            return await orderDB.ListDetailsAsync(orderId);
        }

        public static async Task<OrderDetailViewInfo?> GetOrderDetailAsync(int orderId, int productId)
        {
            return await orderDB.GetDetailAsync(orderId, productId);
        }

        public static async Task<bool> AddOrderDetailAsync(OrderDetail data)
        {
            return await orderDB.AddDetailAsync(data);
        }

        public static async Task<bool> UpdateOrderDetailAsync(OrderDetail data)
        {
            return await orderDB.UpdateDetailAsync(data);
        }

        public static async Task<bool> DeleteOrderDetailAsync(int orderId, int productId)
        {
            return await orderDB.DeleteDetailAsync(orderId, productId);
        }

        #endregion

        #region ===== SAVE ORDER =====

        /// <summary>
        /// Lưu đơn hàng + chi tiết
        /// </summary>
        public static async Task<int> SaveOrderAsync(Order data, IEnumerable<OrderDetail> details)
        {
            // Validate nhẹ ở Business (optional nhưng nên có)
            if (data == null)
                return 0;

            if (details == null || !details.Any())
                return 0;

            return await orderDB.SaveOrderAsync(data, details);
        }

        #endregion
    }
}