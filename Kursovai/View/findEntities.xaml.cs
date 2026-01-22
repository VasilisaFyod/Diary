using Kursovai.ViewModel.FindViewModel;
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
using Kursovai.ViewModel.FindEntitiesViewModel;
namespace Kursovai
{
    /// <summary>
    /// Логика взаимодействия для findEntities.xaml
    /// </summary>
    public partial class findEntities : Page
    {
        public findEntities(string? searchText = null, DateTime? selectedDate = null, int? selectedEmotionId = null)
        {
            InitializeComponent();
            DataContext = new FindEntitesViewModel(searchText, selectedDate, selectedEmotionId);
        }

    }
}
