using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace KirillPrintingEquipment.AppData
{
    public static class NavigationHelper
    {
        public static Frame MainFrame { get; set; }

        public static void NavigateTo(Page Page)
        {
            if (MainFrame != null)
            {
                MainFrame.Navigate(Page);
            }
        }
    }
}
