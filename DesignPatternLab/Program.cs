var builder = WebApplication.CreateBuilder(args);

// --- PHẦN ĐĂNG KÝ SERVICE (Code cũ của bạn ở đây) ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký Singleton Logger (Đừng quên dòng này)
builder.Services.AddSingleton<DesignPatternLab.Services.ILoggerService, DesignPatternLab.Services.LoggerService>();

var app = builder.Build();

// --- PHẦN CẤU HÌNH MIDDLEWARE ---

// Cấu hình Swagger (Quan trọng để hiện giao diện test)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- THÊM 2 DÒNG NÀY ĐỂ CHẠY GIAO DIỆN HTML ---
app.UseDefaultFiles(); // Tự động tìm file index.html
app.UseStaticFiles();  // Cho phép chạy file tĩnh (html, css, js)
// ----------------------------------------------

app.UseAuthorization();

app.MapControllers();

// --- QUAN TRỌNG NHẤT: BẠN PHẢI CÓ DÒNG NÀY Ở CUỐI CÙNG ---
app.Run();