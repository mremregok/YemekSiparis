using Newtonsoft.Json;
using YemekSiparis.Models;

namespace YemekSiparis.Services
{
    public class MenuService
    {
        private readonly string _menuFilePath = "Data/menu.json";
        private readonly ILogger<MenuService> _logger;

        public MenuService(ILogger<MenuService> logger)
        {
            _logger = logger;
            EnsureDataDirectory();
        }

        private void EnsureDataDirectory()
        {
            var directory = Path.GetDirectoryName(_menuFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public Menu? LoadMenu()
        {
            try
            {
                if (File.Exists(_menuFilePath))
                {
                    var json = File.ReadAllText(_menuFilePath);
                    return JsonConvert.DeserializeObject<Menu>(json);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Menü yüklenirken hata oluştu");
            }
            return null;
        }

        public void SaveMenu(Menu menu)
        {
            try
            {
                var json = JsonConvert.SerializeObject(menu, Formatting.Indented);
                File.WriteAllText(_menuFilePath, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Menü kaydedilirken hata oluştu");
                throw new Exception($"Menü kaydedilirken hata: {ex.Message}");
            }
        }

        public Menu ParseMenuFromText(string mainDishesText, string oliveOilText, string saladsText, string appetizersText, DateTime date)
        {
            var menu = new Menu
            {
                Date = date,
                MainDishes = ParseLines(mainDishesText),
                OliveOilDishes = ParseLines(oliveOilText),
                Salads = ParseLines(saladsText),
                Appetizers = ParseLines(appetizersText)
            };

            return menu;
        }

        private List<string> ParseLines(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            return text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(line => line.Trim())
                       .Where(line => !string.IsNullOrWhiteSpace(line))
                       .ToList();
        }
    }
}

