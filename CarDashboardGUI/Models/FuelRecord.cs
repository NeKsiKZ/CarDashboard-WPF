using System;

namespace CarDashboard.Models
{
    public class FuelRecord
    {
        public DateTime Date { get; set; }
        public int Mileage { get; set; }
        public double Liters { get; set; }
        public double PricePerLiter { get; set; }
    }
}