using DesignPatternLab.Models;

namespace DesignPatternLab.Patterns.Builder
{
    public class OrderBuilder
    {
        private Order _order = new Order();

        // Bước 1: Thêm sản phẩm
        public OrderBuilder AddProduct(string productName, double price)
        {
            _order.Products.Add(productName);
            _order.TotalAmount += price;
            return this; // Trả về chính nó để có thể chấm tiếp (Fluent Interface)
        }

        // Bước 2: Nhập địa chỉ
        public OrderBuilder SetAddress(string address)
        {
            _order.ShippingAddress = address;
            return this;
        }

        // Bước 3: Chọn phương thức thanh toán
        public OrderBuilder SetPaymentMethod(string method)
        {
            _order.PaymentMethod = method;
            return this;
        }

        // Bước 4: Thiết lập loại khách hàng
        public OrderBuilder SetCustomerType(string type)
        {
            _order.CustomerType = type;
            return this;
        }

        // Bước cuối: Trả về đơn hàng hoàn chỉnh
        public Order Build()
        {
            return _order;
        }
    }
}