using CarDashboard.Models;
using CarDashboard.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace CarDashboardGUI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DataStorageService _storage;
        private readonly MaintenanceAdvisor _advisor;
        private GarageData _garage;
        private VehicleData _selectedVehicle;
        private string _dashboardStatus;

        // Kolekcje
        private ObservableCollection<MaintenanceRecord> _currentVehicleHistory; // To jest lista FILTROWANA
        private ObservableCollection<FuelRecord> _lastFuelRecords;

        // Nowe auto
        private string _newCarMake = "";
        private string _newCarModel = "";

        // Inputy
        private string _newServiceDesc = "Wymiana oleju";
        private double _newServiceCost = 0;
        private double _newFuelLiters = 0;
        private double _newFuelPrice = 0;
        private string _fuelStatsText = "Dodaj min. 2 tankowania";

        // --- POLA FILTRÓW ---
        private DateTime? _filterDateFrom;
        private DateTime? _filterDateTo;
        private int? _filterKmFrom;
        private int? _filterKmTo;
        private double? _filterCostMin;
        private double? _filterCostMax;
        private string _filterDesc = "";

        // WŁAŚCIWOŚCI FILTRÓW (Każda zmiana odświeża listę)
        public DateTime? FilterDateFrom { get => _filterDateFrom; set { _filterDateFrom = value; OnPropertyChanged(); ApplyFilters(); } }
        public DateTime? FilterDateTo { get => _filterDateTo; set { _filterDateTo = value; OnPropertyChanged(); ApplyFilters(); } }
        public int? FilterKmFrom { get => _filterKmFrom; set { _filterKmFrom = value; OnPropertyChanged(); ApplyFilters(); } }
        public int? FilterKmTo { get => _filterKmTo; set { _filterKmTo = value; OnPropertyChanged(); ApplyFilters(); } }
        public double? FilterCostMin { get => _filterCostMin; set { _filterCostMin = value; OnPropertyChanged(); ApplyFilters(); } }
        public double? FilterCostMax { get => _filterCostMax; set { _filterCostMax = value; OnPropertyChanged(); ApplyFilters(); } }
        public string FilterDesc { get => _filterDesc; set { _filterDesc = value; OnPropertyChanged(); ApplyFilters(); } }

        // --- EDYCJA USTAWIEŃ (Binding) ---
        public int EditOilKm
        {
            get => SelectedVehicle?.Settings.OilChangeIntervalKm ?? 0;
            set { if (SelectedVehicle != null) { SelectedVehicle.Settings.OilChangeIntervalKm = value; OnPropertyChanged(); UpdateDashboard(); } }
        }
        public int EditOilMonths
        {
            get => SelectedVehicle?.Settings.OilChangeIntervalMonths ?? 0;
            set { if (SelectedVehicle != null) { SelectedVehicle.Settings.OilChangeIntervalMonths = value; OnPropertyChanged(); UpdateDashboard(); } }
        }
        public int EditTimingKm
        {
            get => SelectedVehicle?.Settings.TimingBeltIntervalKm ?? 0;
            set { if (SelectedVehicle != null) { SelectedVehicle.Settings.TimingBeltIntervalKm = value; OnPropertyChanged(); UpdateDashboard(); } }
        }
        public int EditTimingMonths
        {
            get => SelectedVehicle?.Settings.TimingBeltIntervalMonths ?? 0;
            set { if (SelectedVehicle != null) { SelectedVehicle.Settings.TimingBeltIntervalMonths = value; OnPropertyChanged(); UpdateDashboard(); } }
        }
        public int EditPadsKm
        {
            get => SelectedVehicle?.Settings.BrakePadsIntervalKm ?? 0;
            set { if (SelectedVehicle != null) { SelectedVehicle.Settings.BrakePadsIntervalKm = value; OnPropertyChanged(); UpdateDashboard(); } }
        }
        public int EditPadsMonths
        {
            get => SelectedVehicle?.Settings.BrakePadsIntervalMonths ?? 0;
            set { if (SelectedVehicle != null) { SelectedVehicle.Settings.BrakePadsIntervalMonths = value; OnPropertyChanged(); UpdateDashboard(); } }
        }
        public int EditDiscsKm
        {
            get => SelectedVehicle?.Settings.BrakeDiscsIntervalKm ?? 0;
            set { if (SelectedVehicle != null) { SelectedVehicle.Settings.BrakeDiscsIntervalKm = value; OnPropertyChanged(); UpdateDashboard(); } }
        }
        public int EditDiscsMonths
        {
            get => SelectedVehicle?.Settings.BrakeDiscsIntervalMonths ?? 0;
            set { if (SelectedVehicle != null) { SelectedVehicle.Settings.BrakeDiscsIntervalMonths = value; OnPropertyChanged(); UpdateDashboard(); } }
        }

        // --- EDYCJA NAZWY AUTA ---
        public string EditMake
        {
            get => SelectedVehicle?.Make ?? "";
            set { if (SelectedVehicle != null) { SelectedVehicle.Make = value; OnPropertyChanged(); ForceRefreshList(); } }
        }
        public string EditModel
        {
            get => SelectedVehicle?.Model ?? "";
            set { if (SelectedVehicle != null) { SelectedVehicle.Model = value; OnPropertyChanged(); ForceRefreshList(); } }
        }

        // WŁAŚCIWOŚCI STANDARDOWE
        public string NewCarMake { get => _newCarMake; set { _newCarMake = value; OnPropertyChanged(); } }
        public string NewCarModel { get => _newCarModel; set { _newCarModel = value; OnPropertyChanged(); } }
        public string NewServiceDescription { get => _newServiceDesc; set { _newServiceDesc = value; OnPropertyChanged(); } }
        public double NewServiceCost { get => _newServiceCost; set { _newServiceCost = value; OnPropertyChanged(); } }
        public double NewFuelLiters { get => _newFuelLiters; set { _newFuelLiters = value; OnPropertyChanged(); } }
        public double NewFuelPrice { get => _newFuelPrice; set { _newFuelPrice = value; OnPropertyChanged(); } }
        public string FuelStatsText { get => _fuelStatsText; set { _fuelStatsText = value; OnPropertyChanged(); } }

        public ObservableCollection<VehicleData> Vehicles { get; set; }
        public ObservableCollection<MaintenanceRecord> CurrentVehicleHistory { get => _currentVehicleHistory; set { _currentVehicleHistory = value; OnPropertyChanged(); } }
        public ObservableCollection<FuelRecord> LastFuelRecords { get => _lastFuelRecords; set { _lastFuelRecords = value; OnPropertyChanged(); } }
        public string DashboardStatus { get => _dashboardStatus; set { _dashboardStatus = value; OnPropertyChanged(); } }

        public int EditableMileage
        {
            get => SelectedVehicle?.CurrentMileage ?? 0;
            set
            {
                if (SelectedVehicle != null && SelectedVehicle.CurrentMileage != value)
                {
                    SelectedVehicle.CurrentMileage = value;
                    OnPropertyChanged();
                    UpdateDashboard();
                }
            }
        }

        public VehicleData SelectedVehicle
        {
            get => _selectedVehicle;
            set
            {
                _selectedVehicle = value;
                OnPropertyChanged();

                // Odśwież właściwości settings
                OnPropertyChanged(nameof(EditMake)); OnPropertyChanged(nameof(EditModel)); OnPropertyChanged(nameof(EditableMileage));
                OnPropertyChanged(nameof(EditOilKm)); OnPropertyChanged(nameof(EditOilMonths));
                OnPropertyChanged(nameof(EditTimingKm)); OnPropertyChanged(nameof(EditTimingMonths));
                OnPropertyChanged(nameof(EditPadsKm)); OnPropertyChanged(nameof(EditPadsMonths));
                OnPropertyChanged(nameof(EditDiscsKm)); OnPropertyChanged(nameof(EditDiscsMonths));

                if (_selectedVehicle != null)
                {
                    ApplyFilters(); // Załaduj i przefiltruj historię
                    UpdateDashboard();
                    CalculateFuelStats();
                }
                else
                {
                    CurrentVehicleHistory = null;
                    LastFuelRecords = null;
                    DashboardStatus = "";
                    FuelStatsText = "";
                }
            }
        }

        public ICommand AddVehicleCommand { get; }
        public ICommand DeleteVehicleCommand { get; }
        public ICommand AddServiceCommand { get; }
        public ICommand AddFuelCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        public MainViewModel()
        {
            _storage = new DataStorageService("car_data_gui.json");
            _advisor = new MaintenanceAdvisor();
            LoadData();

            AddVehicleCommand = new RelayCommand(_ => AddNewVehicle());
            DeleteVehicleCommand = new RelayCommand(_ => DeleteCurrentVehicle(), _ => SelectedVehicle != null);
            AddServiceCommand = new RelayCommand(_ => AddServiceRecord(), _ => SelectedVehicle != null);
            AddFuelCommand = new RelayCommand(_ => AddFuelRecord(), _ => SelectedVehicle != null);
            SaveCommand = new RelayCommand(_ => SaveData());
            ClearFiltersCommand = new RelayCommand(_ => ClearFilters());
        }

        private void LoadData()
        {
            _garage = _storage.LoadData();
            Vehicles = new ObservableCollection<VehicleData>(_garage.Vehicles);
        }

        // --- GŁÓWNA LOGIKA FILTROWANIA I SORTOWANIA ---
        private void ApplyFilters()
        {
            if (SelectedVehicle == null) return;

            // Pobierz wszystkie wpisy
            var query = SelectedVehicle.MaintenanceHistory.AsEnumerable();

            // 1. Filtrowanie daty
            if (FilterDateFrom.HasValue) query = query.Where(x => x.Date.Date >= FilterDateFrom.Value.Date);
            if (FilterDateTo.HasValue) query = query.Where(x => x.Date.Date <= FilterDateTo.Value.Date);

            // 2. Filtrowanie przebiegu
            if (FilterKmFrom.HasValue) query = query.Where(x => x.Mileage >= FilterKmFrom.Value);
            if (FilterKmTo.HasValue) query = query.Where(x => x.Mileage <= FilterKmTo.Value);

            // 3. Filtrowanie kosztu
            if (FilterCostMin.HasValue) query = query.Where(x => x.Cost >= FilterCostMin.Value);
            if (FilterCostMax.HasValue) query = query.Where(x => x.Cost <= FilterCostMax.Value);

            // 4. Filtrowanie opisu (szukanie tekstu)
            if (!string.IsNullOrWhiteSpace(FilterDesc))
            {
                string term = FilterDesc.ToLower();
                query = query.Where(x => x.Description.ToLower().Contains(term));
            }

            // 5. SORTOWANIE (Najnowsze na górze - ZAWSZE)
            query = query.OrderByDescending(x => x.Date);

            // Aktualizacja widoku
            CurrentVehicleHistory = new ObservableCollection<MaintenanceRecord>(query.ToList());
        }

        private void ClearFilters()
        {
            _filterDateFrom = null; _filterDateTo = null;
            _filterKmFrom = null; _filterKmTo = null;
            _filterCostMin = null; _filterCostMax = null;
            _filterDesc = "";

            // Powiadamiamy o wszystkich zmianach na raz
            OnPropertyChanged(nameof(FilterDateFrom)); OnPropertyChanged(nameof(FilterDateTo));
            OnPropertyChanged(nameof(FilterKmFrom)); OnPropertyChanged(nameof(FilterKmTo));
            OnPropertyChanged(nameof(FilterCostMin)); OnPropertyChanged(nameof(FilterCostMax));
            OnPropertyChanged(nameof(FilterDesc));

            ApplyFilters();
        }

        private void AddServiceRecord()
        {
            if (SelectedVehicle == null) return;
            var record = new MaintenanceRecord
            {
                Date = DateTime.Now,
                Description = NewServiceDescription,
                Cost = NewServiceCost,
                Mileage = SelectedVehicle.CurrentMileage
            };

            // Dodaj do głównego modelu
            SelectedVehicle.MaintenanceHistory.Add(record);

            // Odśwież widok przez filtry (to zapewni też sortowanie)
            ApplyFilters();

            UpdateDashboard();
            SaveData();
            MessageBox.Show("Dodano wpis!");
        }

        private void UpdateDashboard()
        {
            if (SelectedVehicle != null)
                DashboardStatus = _advisor.GetDetailedStatus(SelectedVehicle);
        }

        private void AddNewVehicle()
        {
            string make = string.IsNullOrWhiteSpace(NewCarMake) ? "Nowa" : NewCarMake;
            string model = string.IsNullOrWhiteSpace(NewCarModel) ? "Marka" : NewCarModel;

            var newCar = new VehicleData { VehicleId = Guid.NewGuid(), Make = make, Model = model, CurrentMileage = 0 };
            _garage.Vehicles.Add(newCar);
            Vehicles.Add(newCar);
            SelectedVehicle = newCar;
            NewCarMake = ""; NewCarModel = "";
        }

        private void DeleteCurrentVehicle()
        {
            if (SelectedVehicle == null) return;
            if (MessageBox.Show($"Usunąć {SelectedVehicle.Make}?", "Potwierdź", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var toRemove = SelectedVehicle;
                _garage.Vehicles.Remove(toRemove);
                Vehicles.Remove(toRemove);
                SelectedVehicle = null;
            }
        }

        private void ForceRefreshList()
        {
            Vehicles = new ObservableCollection<VehicleData>(Vehicles);
            OnPropertyChanged(nameof(Vehicles));
        }

        private void AddFuelRecord()
        {
            if (SelectedVehicle == null) return;
            if (NewFuelLiters <= 0 || NewFuelPrice <= 0) { MessageBox.Show("Błędne dane paliwa!"); return; }

            var record = new FuelRecord { Date = DateTime.Now, Mileage = SelectedVehicle.CurrentMileage, Liters = NewFuelLiters, PricePerLiter = NewFuelPrice };
            SelectedVehicle.FuelHistory.Add(record);
            CalculateFuelStats();
            SaveData();
            MessageBox.Show("Dodano tankowanie!");
        }

        private void CalculateFuelStats()
        {
            if (SelectedVehicle == null) return;
            var ordered = SelectedVehicle.FuelHistory.OrderByDescending(f => f.Date).ToList();
            LastFuelRecords = new ObservableCollection<FuelRecord>(ordered.Take(2));

            if (ordered.Count < 2) { FuelStatsText = "Brak danych (min. 2 wpisy)"; return; }

            var newest = ordered[0];
            var prev = ordered[1];
            int dist = newest.Mileage - prev.Mileage;

            if (dist <= 0) { FuelStatsText = "Błąd: Brak przyrostu przebiegu"; return; }

            double l100 = (newest.Liters / dist) * 100;
            double cost100 = l100 * newest.PricePerLiter;
            FuelStatsText = $"{l100:F1} L/100km | {cost100:F2} zł";
        }

        private void SaveData() => _storage.SaveData(_garage);

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}