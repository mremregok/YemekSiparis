using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using YemekSiparis.Models;
using YemekSiparis.Services;

namespace YemekSiparis.Pages
{
    public class IndexModel : PageModel
    {
        private readonly MenuService _menuService;
        private readonly OrderService _orderService;
        private readonly TimeService _timeService;
        private readonly ILogger<IndexModel> _logger;
        private readonly IConfiguration _configuration;

        public IndexModel(MenuService menuService, OrderService orderService, TimeService timeService, ILogger<IndexModel> logger, IConfiguration configuration)
        {
            _menuService = menuService;
            _orderService = orderService;
            _timeService = timeService;
            _logger = logger;
            _configuration = configuration;
        }

        public Menu? CurrentMenu { get; set; }
        public List<Order> TodaysOrders { get; set; } = new();
        public string PriceInfo { get; set; } = string.Empty;
        public string DeadlineWarning { get; set; } = string.Empty;
        public bool IsOrderingClosed { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Lütfen ad soyad giriniz")]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Lütfen sipariş detaylarını giriniz")]
        public string OrderDetails { get; set; } = string.Empty;

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            CurrentMenu = _menuService.LoadMenu();
            TodaysOrders = _orderService.LoadOrders();
            LoadOrderSettings();
        }

        private void LoadOrderSettings()
        {
            var deadlineHour = _configuration.GetValue<int>("OrderSettings:DeadlineHour", 11);
            var deadlineMinute = _configuration.GetValue<int>("OrderSettings:DeadlineMinute", 30);
            PriceInfo = _configuration.GetValue<string>("OrderSettings:PriceInfo") ?? "";
            var warningTemplate = _configuration.GetValue<string>("OrderSettings:DeadlineWarning") ?? "";
            
            var deadlineTime = $"{deadlineHour:D2}:{deadlineMinute:D2}";
            DeadlineWarning = string.Format(warningTemplate, deadlineTime);
            
            // Sipariş saati kontrolü
            var now = _timeService.GetNow();
            var deadline = new DateTime(now.Year, now.Month, now.Day, deadlineHour, deadlineMinute, 0);
            IsOrderingClosed = now > deadline;
        }

        public IActionResult OnPost()
        {
            LoadOrderSettings();
            
            // Sipariş saati kontrolü
            if (IsOrderingClosed)
            {
                var deadlineHour = _configuration.GetValue<int>("OrderSettings:DeadlineHour", 11);
                var deadlineMinute = _configuration.GetValue<int>("OrderSettings:DeadlineMinute", 30);
                ErrorMessage = $"❌ Sipariş saati geçmiştir! Siparişler en geç {deadlineHour:D2}:{deadlineMinute:D2} saatine kadar alınmaktadır.";
                
                return RedirectToPage();
            }
            
            if (!ModelState.IsValid)
            {
                ErrorMessage = "⚠️ Lütfen tüm alanları doldurun.";
                return RedirectToPage();
            }

            try
            {
                var order = new Order
                {
                    FullName = FullName,
                    RequestText = OrderDetails,
                    OrderDate = _timeService.GetNow()
                };

                _orderService.AddOrder(order);
                SuccessMessage = "Siparişiniz başarıyla kaydedildi! ✅";
                
                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                // Aynı ad-soyad hatası
                _logger.LogWarning(ex, "Aynı ad-soyad ile sipariş verilmeye çalışıldı: {FullName}", FullName);
                ErrorMessage = ex.Message;
                
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sipariş kaydedilirken hata oluştu");
                ErrorMessage = $"❌ Sipariş kaydedilirken hata oluştu: {ex.Message}";
                
                return RedirectToPage();
            }
        }
    }
}
