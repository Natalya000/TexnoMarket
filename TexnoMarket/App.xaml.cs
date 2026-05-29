using System.Configuration;
using System.Data;
using System.Windows;
using TexnoMarket.Models;

namespace TexnoMarket
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static TexnoMarketContext _context;

        public static TexnoMarketContext GetContext()
        {
            if (_context == null)
            {
                _context = new TexnoMarketContext();
            }
            return _context;
        }
    }

}
