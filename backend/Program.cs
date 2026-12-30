using Azure_LibraryManagement.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Connection string KHÔNG ghi trong source code.
// Khi chạy Docker, nó được truyền vào qua biến môi trường ConnectionStrings__DefaultConnection
// (xem docker-compose.yml). ASP.NET Core tự đọc biến môi trường này.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Chưa cấu hình ConnectionStrings__DefaultConnection (biến môi trường hoặc User Secrets).");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Tạo database và bảng bằng EnsureCreated().
// SQL Server trong container cần vài giây để khởi động, nên thử lại tối đa 10 lần.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            db.Database.EnsureCreated();
            logger.LogInformation("Đã kết nối SQL Server và sẵn sàng database.");
            break;
        }
        catch (Exception ex) when (attempt < 10)
        {
            logger.LogWarning("SQL Server chưa sẵn sàng (lần {Attempt}/10): {Message}", attempt, ex.Message);
            Thread.Sleep(TimeSpan.FromSeconds(5));
        }
    }
}

// Bật Swagger cả khi chạy trong Docker để dễ kiểm tra API
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();

app.Run();
