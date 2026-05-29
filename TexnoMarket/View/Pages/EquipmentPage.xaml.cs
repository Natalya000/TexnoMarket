using Castle.Core.Resource;
using System;
using System.Collections.Generic;
using System.Linq;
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
using TexnoMarket.AppData;
using TexnoMarket.Models;
using TexnoMarket.View.Windows;

namespace TexnoMarket.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для EquipmentPage.xaml
    /// </summary>
    public partial class EquipmentPage : Page
    {
        private readonly TexnoMarketContext _context;
        // инациализируем список для хранения элементов 
        private List<Equipment> _equipment = new List<Equipment>();
        public EquipmentPage()
        {
            InitializeComponent();
            _context = new TexnoMarketContext();

            _equipment = _context.Equipment.ToList();
            EquipmentLv.ItemsSource = _equipment;

        }

        private void SearchBtn_Click(object sender, RoutedEventArgs e)
        {
            string inventoryNumber = InventoryNumberTb.Text;
            string name = NameTb.Text;

            if (string.IsNullOrWhiteSpace(inventoryNumber) &&
                string.IsNullOrWhiteSpace(name))
            {
                EquipmentLv.ItemsSource = _equipment;
                return;
            }

            var filteredEquipments = _equipment.Where(equipment => equipment.InventoryNumber.ToString().Contains(inventoryNumber) &&
                                                     equipment.Name.ToLower().Contains(name.ToLower()));

            EquipmentLv.ItemsSource = filteredEquipments;

        }

        private void EquipmentLv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            Equipment? selectedEquipment = EquipmentLv.SelectedItem as Equipment;

            if (selectedEquipment != null)
            {
                AddEditWindow addEditCustomerWindow = new AddEditWindow(selectedEquipment);
                addEditCustomerWindow.ShowDialog();
                if (addEditCustomerWindow.ShowDialog() == true)
                {
                    EquipmentLv.ItemsSource = _equipment = App.GetContext().Equipment.ToList();
                }
            }
            else
            {
                FeedbackService.Error("Вы не выбрали читателя!");
            }
        }

        private void AddCBtn_Click(object sender, RoutedEventArgs e)
        {
            AddEditWindow addEditCustomerWindow = new AddEditWindow();
            if (addEditCustomerWindow.ShowDialog() == true)
            {
                EquipmentLv.ItemsSource = _equipment = App.GetContext().Equipment.ToList();
            }
        }
    }
}
