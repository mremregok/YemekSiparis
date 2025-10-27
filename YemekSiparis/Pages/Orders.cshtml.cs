using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using YemekSiparis.Models;
using YemekSiparis.Services;

namespace YemekSiparis.Pages
{
    public class OrdersModel : PageModel
    {
        private readonly OrderService _orderService;
        private readonly ILogger<OrdersModel> _logger;

        public OrdersModel(OrderService orderService, ILogger<OrdersModel> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        public List<Order> Orders { get; set; } = new();
        public string OrdersText { get; set; } = string.Empty;

        [TempData]
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
            Orders = _orderService.LoadOrders();
            OrdersText = _orderService.GenerateOrdersText(Orders);
        }

        public IActionResult OnPostDownload()
        {
            try
            {
                var orders = _orderService.LoadOrders();
                
                if (!orders.Any())
                {
                    SuccessMessage = "⚠️ Henüz sipariş bulunmuyor.";
                    return RedirectToPage();
                }

                var fileBytes = _orderService.ExportOrdersToBytes(orders);
                var fileName = $"Siparisler_{DateTime.Now:yyyy-MM-dd_HHmm}.txt";

                return File(fileBytes, "text/plain", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Siparişler indirilirken hata oluştu");
                SuccessMessage = $"❌ Hata: {ex.Message}";
                return RedirectToPage();
            }
        }

        public IActionResult OnPostCopy()
        {
            try
            {
                var orders = _orderService.LoadOrders();
                
                if (!orders.Any())
                {
                    SuccessMessage = "⚠️ Henüz sipariş bulunmuyor.";
                    return RedirectToPage();
                }

                var ordersText = _orderService.GenerateOrdersText(orders);
                
                // Clipboard'a kopyalama işlemi JavaScript ile yapılacak
                TempData["OrdersTextToCopy"] = ordersText;
                
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Siparişler kopyalanırken hata oluştu");
                SuccessMessage = $"❌ Hata: {ex.Message}";
                return RedirectToPage();
            }
        }
    }
}

