using System;

namespace CarDashboard.Models
{
    public class MaintenanceRecord
    {
        public DateTime Date { get; set; }
        public int Mileage { get; set; }
        public string Description { get; set; }
        public double Cost { get; set; }
    }
}