using System;
using System.Collections.Generic;

namespace CarDashboard.Models
{
    public class VehicleData
    {
        public Guid VehicleId { get; set; }
        public string Make { get; set; } = "Nie ustawiono";
        public string Model { get; set; } = "Nie ustawiono";
        public int CurrentMileage { get; set; } = 0;

        public MaintenanceSettings Settings { get; set; } = new MaintenanceSettings();
        public List<MaintenanceRecord> MaintenanceHistory { get; set; } = new List<MaintenanceRecord>();
        public List<FuelRecord> FuelHistory { get; set; } = new List<FuelRecord>();
    }
}