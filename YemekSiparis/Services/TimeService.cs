using System;

namespace YemekSiparis.Services
{
    public class TimeService
    {
        private readonly TimeZoneInfo _turkeyTimeZone;

        public TimeService()
        {
            try
            {
                // Try to find by ID (Windows: "Turkey Standard Time", Linux/Docker: "Europe/Istanbul")
                _turkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
            }
            catch
            {
                try 
                {
                     _turkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
                }
                catch
                {
                     // Fallback to fixed offset UTC+3 if timezone definition is missing
                     _turkeyTimeZone = TimeZoneInfo.CreateCustomTimeZone("Turkey Time", TimeSpan.FromHours(3), "Turkey Time", "Turkey Time");
                }
            }
        }

        public DateTime GetNow()
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _turkeyTimeZone);
        }

        public DateTime GetToday()
        {
            return GetNow().Date;
        }
    }
}
