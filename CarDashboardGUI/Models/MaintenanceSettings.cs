namespace CarDashboard.Models
{
    public class MaintenanceSettings
    {
        // Olej
        public int OilChangeIntervalKm { get; set; } = 10000;
        public int OilChangeIntervalMonths { get; set; } = 12;

        // Rozrząd
        public int TimingBeltIntervalKm { get; set; } = 60000;
        public int TimingBeltIntervalMonths { get; set; } = 60;

        // Klocki Hamulcowe
        public int BrakePadsIntervalKm { get; set; } = 30000;
        public int BrakePadsIntervalMonths { get; set; } = 24;

        // Tarcze Hamulcowe
        public int BrakeDiscsIntervalKm { get; set; } = 60000;
        public int BrakeDiscsIntervalMonths { get; set; } = 48;
    }
}