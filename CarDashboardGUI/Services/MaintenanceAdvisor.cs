using CarDashboard.Models;
using System;
using System.Linq;
using System.Text;

namespace CarDashboard.Services
{
    public class MaintenanceAdvisor
    {
        public string GetDetailedStatus(VehicleData data)
        {
            StringBuilder report = new StringBuilder();

            // 1. Olej
            CheckPart(data, report,
                keywords: new[] { "olej", "oil" },
                intervalKm: data.Settings.OilChangeIntervalKm,
                intervalMonths: data.Settings.OilChangeIntervalMonths,
                partName: "Olej silnikowy");

            report.AppendLine();

            // 2. Rozrząd
            CheckPart(data, report,
                keywords: new[] { "rozrząd", "rozrzad", "pasek", "łańcuch" },
                intervalKm: data.Settings.TimingBeltIntervalKm,
                intervalMonths: data.Settings.TimingBeltIntervalMonths,
                partName: "Rozrząd");

            report.AppendLine();

            // 3. Klocki Hamulcowe
            CheckPart(data, report,
                keywords: new[] { "klocki", "kloczek" },
                intervalKm: data.Settings.BrakePadsIntervalKm,
                intervalMonths: data.Settings.BrakePadsIntervalMonths,
                partName: "Klocki hamulcowe");

            report.AppendLine();

            // 4. Tarcze Hamulcowe
            CheckPart(data, report,
                keywords: new[] { "tarcze", "tarcza" },
                intervalKm: data.Settings.BrakeDiscsIntervalKm,
                intervalMonths: data.Settings.BrakeDiscsIntervalMonths,
                partName: "Tarcze hamulcowe");

            if (report.Length < 10)
                return "Brak historii serwisowej. Zalecany pełny przegląd.";

            return report.ToString();
        }

        private void CheckPart(VehicleData data, StringBuilder sb, string[] keywords, int intervalKm, int intervalMonths, string partName)
        {
            var lastRecord = data.MaintenanceHistory
                .Where(r => keywords.Any(k => r.Description.ToLower().Contains(k)))
                .OrderByDescending(r => r.Date)
                .FirstOrDefault();

            if (lastRecord == null)
            {
                sb.AppendLine($"⚠ {partName}: Brak danych.");
                return;
            }

            int kmSince = data.CurrentMileage - lastRecord.Mileage;
            int monthsSince = (int)((DateTime.Now - lastRecord.Date).TotalDays / 30.44);

            int kmLeft = intervalKm - kmSince;
            int monthsLeft = intervalMonths - monthsSince;

            if (kmLeft <= 0 || monthsLeft <= 0)
            {
                sb.AppendLine($"❌ {partName}: WYMIANA!");
                if (kmLeft <= 0) sb.AppendLine($"   (Limit km przekroczony o {-kmLeft})");
                if (monthsLeft <= 0) sb.AppendLine($"   (Czas przekroczony o {-monthsLeft} mies.)");
            }
            else
            {
                sb.AppendLine($"✅ {partName}: OK.");
                sb.AppendLine($"   Zostało: {kmLeft} km lub {monthsLeft} mies.");
            }
        }
    }
}