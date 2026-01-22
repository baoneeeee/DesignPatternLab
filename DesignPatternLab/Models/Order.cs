using System.Collections.Generic;

namespace DesignPatternLab.Models
{
    public class Order
    {
        // Danh sách các sản phẩm đã mua
        public List<string> Products { get; set; } = new List<string>();

        // Tổng tiền đơn hàng
        public double TotalAmount { get; set; }

        // Địa chỉ giao hàng
        public string ShippingAddress { get; set; }

        // Phương thức thanh toán (Cash/Paypal/VNPay)
        public string PaymentMethod { get; set; }

        // Loại khách hàng (VIP/Regular)
        public string CustomerType { get; set; }

        // Hàm này giúp in thông tin đơn hàng ra đẹp hơn khi log
        public override string ToString()
        {
            return $"[Order Info] Sản phẩm: {string.Join(", ", Products)} | Tổng tiền: {TotalAmount}$ | Đia chỉ: {ShippingAddress}";
        }
    }
}