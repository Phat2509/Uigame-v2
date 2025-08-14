using Microsoft.EntityFrameworkCore;
using Uigame.Models;
using Uigame.appDBContext;
using Uigame.Services;
using Uigame.IService;
using Uigame.Service;

var builder = WebApplication.CreateBuilder(args);

// ✅ Dùng localhost thay vì 0.0.0.0
builder.WebHost.UseUrls("http://0.0.0.0:5294"); // ← đã sửa tại đây

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cấu hình CORS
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

// Cấu hình DB + DI
builder.Services.Configure<DbSettings>(builder.Configuration.GetSection("DbSettings"));
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetSection("DbSettings:ConnectionString").Value));

builder.Services.AddScoped<IRegisterService, RegisterService>();
builder.Services.AddScoped<IDatTenService, DatTenService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserCameraSettingsService, UserCameraSettingsService>();
builder.Services.AddScoped<IUserProgressService, UserProgressService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GameDbContext>();
}

// Use CORS
app.UseCors(MyAllowSpecificOrigins);

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// app.UseHttpsRedirection(); // Không bắt buộc

app.MapControllers();
app.Run();
