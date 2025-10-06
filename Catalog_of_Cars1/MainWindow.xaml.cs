using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static Catalog_of_Cars1.MainWindow;

namespace Catalog_of_Cars1
{
    public partial class MainWindow : Window
    {
        public enum CarType
        {
            Sedan,
            SUV,
            Truck,
            Coupe,
            Other
        }

        public class Car
        {
            public string Brand { get; set; }
            public string Model { get; set; }
            public int Year { get; set; }
            public CarType Type { get; set; }
            public decimal Price { get; set; }
        }

        private List<Car> cars = new List<Car>();

        public MainWindow()
        {
            InitializeComponent();

            cars.Add(new Car { Brand = "Mercedes", Model = "ML350", Year = 2006, Type = CarType.SUV, Price = 10000 });
            cars.Add(new Car { Brand = "BMW", Model = "x7", Year = 2019, Type = CarType.SUV, Price = 93595 });
            cars.Add(new Car { Brand = "Audi", Model = "A7", Year = 2011, Type = CarType.Sedan, Price = 14500 });

            CarsDataGrid.ItemsSource = cars;

            TypeFilterComboBox.ItemsSource = Enum.GetValues(typeof(CarType)); //Filling the types for combobox
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (CarsDataGrid.SelectedItem is Car car)
            {
                car.Price += 1000;

                RefreshDataGrid();
            }
            else
            {
                MessageBox.Show("Choose the auto for editing!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var newCar = new Car { Brand = "New", Model = "Model", Year = DateTime.Now.Year, Type = CarType.Other, Price = 0 };
            cars.Add(newCar);

            RefreshDataGrid();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (CarsDataGrid.SelectedItem is Car car)
            {
                var result = MessageBox.Show($"Are you sure you want to delete {car.Brand} {car.Model}?", "Deleting",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    cars.Remove(car);
                    RefreshDataGrid();
                }
            }
            else
            {
                MessageBox.Show("Choose the auto for deliting!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RefreshDataGrid()
        {
            CarsDataGrid.ItemsSource = null;
            CarsDataGrid.ItemsSource = cars;
        }

        private void FilterButtonBrand_Click(object sender, RoutedEventArgs e)
        {
            string brandFilter = BrandFilterTextBox.Text.ToLower();

            var filtered = cars.Where(c =>
                string.IsNullOrWhiteSpace(brandFilter) || c.Brand.ToLower().Contains(brandFilter)
            ).ToList();

            CarsDataGrid.ItemsSource = filtered;
        }

        private void FilterButtonType_Click(object sender, RoutedEventArgs e)
        {
            var typeFilter = (CarType?)TypeFilterComboBox.SelectedItem;

            var filtered = cars.Where(c =>
                !typeFilter.HasValue || c.Type == typeFilter.Value
            ).ToList();

            CarsDataGrid.ItemsSource = filtered;
        }

        private void ClearFilterButton_Click(object sender, RoutedEventArgs e)
        {
            BrandFilterTextBox.Text = "Filter for Brands";
            TypeFilterComboBox.SelectedIndex = 0;

            CarsDataGrid.ItemsSource = cars;
        }
    }
}
