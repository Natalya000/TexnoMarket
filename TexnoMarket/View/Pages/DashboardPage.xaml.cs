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
using TexnoMarket.Models;

namespace TexnoMarket.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для DashboardPage.xaml
    /// </summary>
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            // кол-во записей
            CategoryTbl.Text = App.GetContext().Categories.Count().ToString();
            RabotTbl.Text = App.GetContext().Equipment.Count(equipment => equipment.StatusId == 6).ToString();
            RemontTbl.Text = App.GetContext().Equipment.Count(equipment => equipment.StatusId == 7).ToString();
            SpisTbl.Text = App.GetContext().Equipment.Count(equipment => equipment.StatusId == 8).ToString();
        }
    }
}
