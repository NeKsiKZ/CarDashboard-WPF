using CarDashboard.Models;
using System.IO;
using System.Text.Json;
using System;

namespace CarDashboard.Services
{
    public class DataStorageService
    {
        private readonly string _filePath;

        public DataStorageService(string filePath)
        {
            _filePath = filePath;
        }

        public GarageData LoadData()
        {
            if (!File.Exists(_filePath))
            {
                return new GarageData();
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<GarageData>(json) ?? new GarageData();
            }
            catch (System.Exception)
            {
                return new GarageData();
            }
        }

        public void SaveData(GarageData data)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(_filePath, json);
        }

        public void DeleteData()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    File.Delete(_filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Wystąpił błąd podczas usuwania pliku: {ex.Message}");
            }
        }
    }
}