using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TexnoMarket.Models;

namespace TexnoMarket.AppData
{
    internal class CredentialsService
    {
        public static User? User { get; set; }
        public static bool HasUser
        {
            get
            {
                return User != null;
            }
        }
        public static void ClearData()
        {
            User = null;
        }
    }
}
