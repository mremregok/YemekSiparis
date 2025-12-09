using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using YemekSiparis.Models;
using YemekSiparis.Services;

namespace YemekSiparis.Pages
{
    public class MenuManagementModel : PageModel
    {
        private readonly MenuService _menuService;
        private readonly ILogger<MenuManagementModel> _logger;
        private readonly TimeService _timeService;

        public MenuManagementModel(MenuService menuService, ILogger<MenuManagementModel> logger, TimeService timeService)
        {
            _menuService = menuService;
            _logger = logger;
            _timeService = timeService;
            MenuDate = _timeService.GetToday();
        }

        public Menu? CurrentMenu { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Lütfen menü tarihini seçiniz")]
        public DateTime MenuDate { get; set; }

        [BindProperty]
        public string MainDishesText { get; set; } = string.Empty;

        [BindProperty]
        public string OliveOilText { get; set; } = string.Empty;

        [BindProperty]
        public string SaladsText { get; set; } = string.Empty;

        [BindProperty]
        public string AppetizersText { get; set; } = string.Empty;

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            CurrentMenu = _menuService.LoadMenu();
            
            if (CurrentMenu != null)
            {
                MenuDate = CurrentMenu.Date;
                MainDishesText = string.Join(Environment.NewLine, CurrentMenu.MainDishes);
                OliveOilText = string.Join(Environment.NewLine, CurrentMenu.OliveOilDishes);
                SaladsText = string.Join(Environment.NewLine, CurrentMenu.Salads);
                AppetizersText = string.Join(Environment.NewLine, CurrentMenu.Appetizers);
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var menu = _menuService.ParseMenuFromText(
                    MainDishesText,
                    OliveOilText,
                    SaladsText,
                    AppetizersText,
                    MenuDate
                );

                _menuService.SaveMenu(menu);
                SuccessMessage = "Menü başarıyla kaydedildi! ✅";
                
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Menü kaydedilirken hata oluştu");
                ErrorMessage = $"Menü kaydedilirken hata oluştu: {ex.Message}";
                return Page();
            }
        }
    }
}

