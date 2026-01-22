namespace DesignPatternLab.Patterns.AbstractFactory
{
    // --- 1. ĐỊNH NGHĨA CÁC SẢN PHẨM (Abstract Product) ---
    public interface IEmail { string SendEmail(string content); }
    public interface ISms { string SendSms(string content); }

    // --- 2. CÁC SẢN PHẨM CỤ THỂ (Concrete Products) ---

    // Dành cho khách THƯỜNG (Regular)
    public class RegularEmail : IEmail
    {
        public string SendEmail(string c) => $"[Regular Email] Gửi mail thường: {c}";
    }
    public class RegularSms : ISms
    {
        public string SendSms(string c) => $"[Regular SMS] Gửi tin nhắn thường: {c}";
    }

    // Dành cho khách VIP
    public class VipEmail : IEmail
    {
        public string SendEmail(string c) => $"[VIP Email] Gửi mail HTML đẹp, có icon: {c}";
    }
    public class VipSms : ISms
    {
        public string SendSms(string c) => $"[VIP SMS] Gửi tin nhắn siêu tốc (Priority High): {c}";
    }

    // --- 3. ABSTRACT FACTORY (Nhà máy trừu tượng) ---
    // Quy định nhà máy nào cũng phải sản xuất đủ bộ: 1 Email + 1 SMS
    public interface INotificationFactory
    {
        IEmail CreateEmail();
        ISms CreateSms();
    }

    // --- 4. CONCRETE FACTORIES (Các nhà máy cụ thể) ---

    // Nhà máy sản xuất đồ cho khách Thường
    public class RegularNotificationFactory : INotificationFactory
    {
        public IEmail CreateEmail() => new RegularEmail();
        public ISms CreateSms() => new RegularSms();
    }

    // Nhà máy sản xuất đồ cho khách VIP
    public class VipNotificationFactory : INotificationFactory
    {
        public IEmail CreateEmail() => new VipEmail();
        public ISms CreateSms() => new VipSms();
    }
}