namespace YemekSiparis.Models
{
    public class Menu
    {
        public DateTime Date { get; set; }
        public List<string> MainDishes { get; set; } = new List<string>();
        public List<string> OliveOilDishes { get; set; } = new List<string>();
        public List<string> Salads { get; set; } = new List<string>();
        public List<string> Appetizers { get; set; } = new List<string>();
    }
}

