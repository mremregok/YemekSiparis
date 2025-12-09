using Microsoft.AspNetCore.DataProtection;
using System.Text;
using YemekSiparis.Services;

namespace YemekSiparis
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Data Protection ile Antiforgery Token yapılandırması
            var dataProtectionKey = builder.Configuration.GetValue<string>("DataProtectionKey");
            if (!string.IsNullOrEmpty(dataProtectionKey))
            {
                var keyBytes = Encoding.UTF8.GetBytes(dataProtectionKey);
                builder.Services.AddDataProtection()
                    .PersistKeysToFileSystem(new DirectoryInfo("./Data"))
                    .SetApplicationName("YemekSiparis");
            }

            // Add services to the container.
            builder.Services.AddRazorPages();
            
            // Antiforgery servisi
            builder.Services.AddAntiforgery(options =>
            {
                options.HeaderName = "X-CSRF-TOKEN";
            });
            
            // Servislerimizi ekle
            builder.Services.AddSingleton<MenuService>();
            builder.Services.AddSingleton<OrderService>();
            builder.Services.AddSingleton<TimeService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Index");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
