namespace DesignPatternLab.Patterns.FactoryMethod
{
    // --- 1. Interface chung cho mọi hình thức thanh toán ---
    public interface IPayment
    {
        string Pay(double amount);
    }

    // --- 2. Các class xử lý thanh toán cụ thể ---

    // Thanh toán tiền mặt
    public class CashPayment : IPayment
    {
        public string Pay(double amount)
        {
            return $"Đã thanh toán {amount}$ bằng TIỀN MẶT tại quầy.";
        }
    }

    // Thanh toán Paypal
    public class PaypalPayment : IPayment
    {
        public string Pay(double amount)
        {
            return $"Đã thanh toán {amount}$ qua cổng PAYPAL (Success).";
        }
    }

    // Thanh toán VNPay
    public class VNPayPayment : IPayment
    {
        public string Pay(double amount)
        {
            return $"Đã thanh toán {amount}$ qua mã QR VNPAY (Success).";
        }
    }

    // --- 3. CLASS FACTORY (Nhà máy sản xuất đối tượng thanh toán) ---
    public class PaymentFactory
    {
        public static IPayment CreatePayment(string type)
        {
            // Kiểm tra loại thanh toán khách gửi lên để trả về đối tượng tương ứng
            // ToLower() giúp không phân biệt hoa thường (VNPAY hay vnpay đều được)
            switch (type.ToLower())
            {
                case "paypal":
                    return new PaypalPayment();
                case "vnpay":
                    return new VNPayPayment();
                case "cash":
                default:
                    return new CashPayment(); // Mặc định là tiền mặt nếu không tìm thấy
            }
        }
    }
}