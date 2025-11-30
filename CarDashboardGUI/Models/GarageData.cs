using System.Collections.Generic;

namespace CarDashboard.Models
{
    public class GarageData
    {
        public List<VehicleData> Vehicles { get; set; } = new List<VehicleData>();
    }
}