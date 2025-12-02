using KirillPrintingEquipment.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace KirillPrintingEquipment
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static KirillPrintingEquipmentEntities context = new KirillPrintingEquipmentEntities();
    }
}
