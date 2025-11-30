namespace CarDashboard.Models
{
    public class MaintenanceSettings
    {
        public int OilChangeIntervalKm { get; set; } = 10000;
        public int OilChangeIntervalMonths { get; set; } = 12;

        public int TimingBeltIntervalKm { get; set; } = 60000;
        public int TimingBeltIntervalMonths { get; set; } = 60;

        public int BrakePadsIntervalKm { get; set; } = 30000;
        public int BrakePadsIntervalMonths { get; set; } = 24;

        public int BrakeDiscsIntervalKm { get; set; } = 60000;
        public int BrakeDiscsIntervalMonths { get; set; } = 48;
    }
}