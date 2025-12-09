using System.Text;
using Newtonsoft.Json;
using YemekSiparis.Models;

namespace YemekSiparis.Services
{
    public class OrderService
    {
        private readonly string _ordersFilePath = "Data/orders.json";
        private readonly ILogger<OrderService> _logger;
        private readonly TimeService _timeService;

        public OrderService(ILogger<OrderService> logger, TimeService timeService)
        {
            _logger = logger;
            _timeService = timeService;
            EnsureDataDirectory();
        }

        private void EnsureDataDirectory()
        {
            var directory = Path.GetDirectoryName(_ordersFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public List<Order> LoadOrders()
        {
            try
            {
                if (File.Exists(_ordersFilePath))
                {
                    var json = File.ReadAllText(_ordersFilePath);
                    var orders = JsonConvert.DeserializeObject<List<Order>>(json) ?? new List<Order>();
                    
                    // Eski siparişleri temizle (bugünün tarihinden önceki)
                    var today = _timeService.GetToday();
                    orders = orders.Where(o => o.OrderDate.Date == today).ToList();
                    
                    // Temizlenmiş listeyi kaydet
                    SaveOrders(orders);
                    
                    return orders;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Siparişler yüklenirken hata oluştu");
            }
            return new List<Order>();
        }

        public void SaveOrders(List<Order> orders)
        {
            try
            {
                var json = JsonConvert.SerializeObject(orders, Formatting.Indented);
                File.WriteAllText(_ordersFilePath, json);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Siparişler kaydedilirken hata oluştu");
                throw new Exception($"Siparişler kaydedilirken hata: {ex.Message}");
            }
        }

        public void AddOrder(Order order)
        {
            var orders = LoadOrders();
            
            // Aynı ad-soyad kontrolü
            var existingOrder = orders.FirstOrDefault(o => 
                o.FullName.Trim().Equals(order.FullName.Trim(), StringComparison.OrdinalIgnoreCase));
            
            if (existingOrder != null)
            {
                throw new InvalidOperationException($"'{order.FullName}' adına zaten bir sipariş mevcut. Lütfen farklı bir ad kullanın veya mevcut siparişi düzenleyin.");
            }
            
            order.OrderDate = _timeService.GetNow();
            orders.Add(order);
            SaveOrders(orders);
        }

        public string GenerateOrdersText(List<Order> orders)
        {
            var txtContent = new StringBuilder();
            
            foreach (var order in orders)
            {
                txtContent.AppendLine($"---{order.FullName}---");
                txtContent.AppendLine(order.RequestText);
                txtContent.AppendLine(); // boş satır
            }

            return txtContent.ToString();
        }

        public byte[] ExportOrdersToBytes(List<Order> orders)
        {
            var content = GenerateOrdersText(orders);
            return Encoding.UTF8.GetBytes(content);
        }
    }
}

