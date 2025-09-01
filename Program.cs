using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace TestCookie
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ✅ Add services
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ✅ Add CORS policy to allow frontend access + cookies
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(
                        "http://localhost:3000",
                        "http://192.168.1.20:3000",
                        "https://yourdomain.com" // nếu bạn deploy sau này
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials(); // ✅ bắt buộc để cookie hoạt động
                });
            });

            var app = builder.Build();

            // ✅ Swagger cho môi trường dev
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                app.UseHttpsRedirection(); // ✅ chỉ dùng khi chạy HTTPS
            }

            // ✅ Middleware thứ tự đúng
            app.UseRouting();              // ✅ định tuyến trước
            app.UseCors("AllowFrontend"); // ✅ áp dụng CORS sau routing
            app.UseAuthorization();       // ✅ nếu bạn dùng [Authorize] sau này

            app.MapControllers();         // ✅ ánh xạ các controller
            app.Run();
        }
    }
}