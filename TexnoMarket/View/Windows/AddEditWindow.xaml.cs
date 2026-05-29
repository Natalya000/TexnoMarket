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
using System.Windows.Shapes;
using TexnoMarket.AppData;
using TexnoMarket.Models;

namespace TexnoMarket.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        List<Status> _statuses = App.GetContext().Statuses.ToList();
        List<Location> _locations = App.GetContext().Locations.ToList();
        public AddEditWindow(Equipment selectedEquipment)
        {
            InitializeComponent();
            Title = "Редактирование читателя";
            AddBtn.Visibility = Visibility.Collapsed;
            SaveBtn.Visibility = Visibility.Visible;

            DataContext = selectedEquipment;

        }
        public AddEditWindow()
        {
            InitializeComponent();
            Title = "Добавление читателя";
            AddBtn.Visibility = Visibility.Visible;
            SaveBtn.Visibility = Visibility.Collapsed;

            INTb.Text = GenerateInventoryNumber();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.GetContext().SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                FeedbackService.Error(ex);
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            
        }
        private string GenerateInventoryNumber()
        {
            int lastInventoryNumber = Convert.ToInt32();
            

            return $"C{lastInventoryNumber}";
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
