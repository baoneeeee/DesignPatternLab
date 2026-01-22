namespace DesignPatternLab.Services
{
    public class LoggerService : ILoggerService
    {
        private readonly Guid _id; // Mã định danh riêng của instance này

        public LoggerService()
        {
            // Mỗi lần khởi tạo sẽ sinh ra một mã mới
            _id = Guid.NewGuid();
        }

        public void Log(string message)
        {
            Console.WriteLine($"[Log ID: {_id}] {message}");
        }

        public string GetInstanceId()
        {
            return _id.ToString();
        }
    }
}