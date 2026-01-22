using Microsoft.AspNetCore.Mvc;
using DesignPatternLab.Services;
using DesignPatternLab.Patterns.Builder;
using DesignPatternLab.Patterns.FactoryMethod;
using DesignPatternLab.Patterns.AbstractFactory;
using DesignPatternLab.Models; // Đừng quên dòng này

namespace DesignPatternLab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly ILoggerService _logger;

        // --- 1. DATABASE GIẢ LẬP (Lưu trên RAM) ---
        // Biến static giúp dữ liệu tồn tại xuyên suốt chừng nào server còn chạy
        private static List<Order> _databaseOrders = new List<Order>();
        private static int _orderIdCounter = 1;

        public OrderController(ILoggerService logger)
        {
            _logger = logger;
        }

        // API Mua hàng
        [HttpPost("checkout")]
        public IActionResult Checkout(string paymentType, string customerType)
        {
            _logger.Log($"Đơn hàng #{_orderIdCounter}: Bắt đầu xử lý...");

            // 1. Tạo đơn hàng (Builder)
            var order = new OrderBuilder()
                .AddProduct("Laptop Dell XPS 15", 2000) // Đổi tên sp chút cho sinh động
                .SetAddress("Số 123, Võ Văn Ngân, Thủ Đức")
                .SetPaymentMethod(paymentType)
                .SetCustomerType(customerType)
                .Build();

            // 2. Thanh toán (Factory Method)
            IPayment paymentProcessor = PaymentFactory.CreatePayment(order.PaymentMethod);
            string paymentInfo = paymentProcessor.Pay(order.TotalAmount);

            // 3. Gửi thông báo (Abstract Factory)
            INotificationFactory notificationFactory;
            if (order.CustomerType.ToLower() == "vip")
                notificationFactory = new VipNotificationFactory();
            else
                notificationFactory = new RegularNotificationFactory();

            var emailService = notificationFactory.CreateEmail();
            var smsService = notificationFactory.CreateSms();
            string emailLog = emailService.SendEmail("Xác nhận đơn hàng.");
            string smsLog = smsService.SendSms("Cảm ơn quý khách.");

            // --- 4. LƯU VÀO DATABASE GIẢ LẬP ---
            _databaseOrders.Add(order);
            _logger.Log($"-> Đã lưu đơn hàng #{_orderIdCounter} vào kho dữ liệu.");
            _orderIdCounter++;

            return Ok(new
            {
                Message = "Đặt hàng thành công!",
                OrderId = _orderIdCounter - 1, // Trả về ID đơn hàng
                OrderDetails = order,
                PaymentInfo = paymentInfo,
                NotificationInfo = new { Email = emailLog, SMS = smsLog }
            });
        }

        // --- 5. API MỚI: XEM TẤT CẢ ĐƠN HÀNG ĐÃ LƯU ---
        [HttpGet("all-orders")]
        public IActionResult GetAllOrders()
        {
            _logger.Log("Admin đang xem danh sách đơn hàng.");
            return Ok(_databaseOrders); // Trả về danh sách đang lưu trong RAM
        }
    }
}