using Microsoft.EntityFrameworkCore;
using Uigame.Models;
using Uigame.appDBContext;
using Uigame.Services;
using Uigame.IService;
using Uigame.Service;

var builder = WebApplication.CreateBuilder(args);

// ✅ Cho phép API chạy ngoài LAN
builder.WebHost.UseUrls("http://0.0.0.0:5294");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ CORS
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin()
                                .AllowAnyMethod()
                                .AllowAnyHeader();
                      });
});

// ✅ Lấy connection string từ appsettings.json
var connectionString = builder.Configuration.GetSection("DbSettings:ConnectionString").Value;

builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlServer(connectionString));

// ✅ Đăng ký DI
builder.Services.AddScoped<IRegisterService, RegisterService>();
builder.Services.AddScoped<IDatTenService, DatTenService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserCameraSettingsService, UserCameraSettingsService>();
builder.Services.AddScoped<IUserProgressService, UserProgressService>();

var app = builder.Build();

// ✅ Khởi tạo DB context (nếu cần migrate)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GameDbContext>();
    // context.Database.Migrate(); // Bật nếu muốn auto migrate
}

// ✅ Middleware
app.UseCors(MyAllowSpecificOrigins);

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
