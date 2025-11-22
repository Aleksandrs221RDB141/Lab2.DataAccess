using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab2.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Lab3.WpfApplication.ViewModels
{
    public class MainWindowViewModel : ObservableObject
    {
        private readonly OwnerDbContext _db;

        // Speciāla opcija, lai atslēgtu filtru pēc markas
        private const string AllBrandsOption = "— Visas markas —";

        public ObservableCollection<Owner> Owners { get; }

        private ObservableCollection<Car> _cars;
        public ObservableCollection<Car> Cars
        {
            get => _cars;
            set => SetProperty(ref _cars, value);
        }

        private Owner _selectedOwner;
        public Owner SelectedOwner
        {
            get => _selectedOwner;
            set => SetProperty(ref _selectedOwner, value);
        }

        private string _filterName;
        public string FilterName
        {
            get => _filterName;
            set => SetProperty(ref _filterName, value);
        }

        private string _filterSurname;
        public string FilterSurname
        {
            get => _filterSurname;
            set => SetProperty(ref _filterSurname, value);
        }

        private string _selectedBrand;
        public string SelectedBrand
        {
            get => _selectedBrand;
            set => SetProperty(ref _selectedBrand, value);
        }

        public ObservableCollection<string> Brands { get; } = new();

        public IRelayCommand SearchCommand { get; }
        public IRelayCommand DeleteCommand { get; }

        public IRelayCommand SelectedOwnerCommand { get; }

        public MainWindowViewModel()
        {
            _db = new OwnerDbContext();

            // ===== Ielādējam īpašniekus + viņu automašīnas =====
            Owners = new ObservableCollection<Owner>(
                _db.Owners
                   .Include(o => o.Cars)
                   .ToList()
            );

            // ===== Statistika (debug) =====
            int ownerCount = _db.Owners.Count();
            int carCount = _db.Cars.Count();

            Debug.WriteLine($"[DEBUG] Īpašnieku skaits DB: {ownerCount}");
            Debug.WriteLine($"[DEBUG] Auto skaits DB: {carCount}");

            foreach (var owner in Owners)
            {
                Debug.WriteLine($"Īpašnieks: {owner.ID} — {owner.Name} {owner.Surname}, Auto: {owner.Cars.Count}");
            }

            // Ja nav datu – paziņojums
            if (ownerCount == 0)
            {
                MessageBox.Show(
                    "Datu bāzē nav neviena ieraksta.\nLūdzu, pievienojiet datus, lai tie tiktu attēloti.",
                    "Tukša datu bāze",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }

            // ===== Sagatavojam marku sarakstu ComboBox filtram (uzdevums 9) =====
            Brands.Clear();

            // 1. opcija – bez filtra
            Brands.Add(AllBrandsOption);

            var brands = _db.Cars
                            .Select(c => c.Brand)
                            .Distinct()
                            .OrderBy(b => b)
                            .ToList();

            foreach (var b in brands)
                Brands.Add(b);

            // Pēc noklusējuma – nerakstām filtru pēc markas
            SelectedBrand = AllBrandsOption;

            // ===== Komandas =====
            SelectedOwnerCommand = new RelayCommand(LoadCars);

            // Uzdevums 8: filtrēšana
            SearchCommand = new RelayCommand(FilterData);

            // Uzdevums 9: dzēšana (parent + child)
            DeleteCommand = new RelayCommand(DeleteOwner);
        }


        private void LoadCars()
        {
            if (SelectedOwner == null)
            {
                Cars = new ObservableCollection<Car>();
                return;
            }

            Cars = new ObservableCollection<Car>(
                _db.Cars
                   .Include(c => c.owner)
                   .Where(c => c.owner.ID == SelectedOwner.ID)
                   .ToList()
            );

            Debug.WriteLine($"[DEBUG] Loaded {Cars.Count} cars for owner {SelectedOwner.Name}");
        }

        private void FilterData()
        {
            var query = _db.Owners
                           .Include(o => o.Cars)
                           .AsQueryable();

            // Filtrs pēc vārda
            if (!string.IsNullOrWhiteSpace(FilterName))
                query = query.Where(o => o.Name.Contains(FilterName));

            // Filtrs pēc uzvārda
            if (!string.IsNullOrWhiteSpace(FilterSurname))
                query = query.Where(o => o.Surname.Contains(FilterSurname));

            // Filtrs pēc markas – tikai ja nav izvēlēta "— Visas markas —"
            if (!string.IsNullOrWhiteSpace(SelectedBrand) &&
                SelectedBrand != AllBrandsOption)
            {
                query = query.Where(o => o.Cars.Any(c => c.Brand == SelectedBrand));
            }

            Owners.Clear();
            foreach (var owner in query.ToList())
                Owners.Add(owner);

            SelectedOwner = null;
            Cars = new ObservableCollection<Car>();

            Debug.WriteLine("[DEBUG] Filtrēšana pabeigta.");
        }

        private void DeleteOwner()
        {
            if (SelectedOwner == null)
                return;

            var carsToDelete = _db.Cars
                                  .Where(c => c.owner.ID == SelectedOwner.ID)
                                  .ToList();

            _db.Cars.RemoveRange(carsToDelete);
            _db.Owners.Remove(SelectedOwner);

            _db.SaveChanges();

            Owners.Remove(SelectedOwner);
            SelectedOwner = null;
            Cars = new ObservableCollection<Car>();

            Debug.WriteLine("[DEBUG] Īpašnieks un viņa automašīnas dzēsti.");
        }
    }
}
