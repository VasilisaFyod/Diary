using Kursovai.ViewModel;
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
using Kursovai.ViewModel.SelectEntitiesViewModel;
namespace Kursovai
{
    /// <summary>
    /// Логика взаимодействия для SelectEntities.xaml
    /// </summary>
    public partial class SelectEntities : Page
    {
        public SelectEntities(DateTime selectedDate)
        {
            InitializeComponent();
            DataContext = new SelectEntitiesViewModel(selectedDate);
        }
    }
}
