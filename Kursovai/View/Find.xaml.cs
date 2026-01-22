using Kursovai.Model;
using Kursovai.ViewModel.FindViewModel;
using System.Windows;
using System.Windows.Controls;
namespace Kursovai
{
    /// <summary>
    /// Логика взаимодействия для Find.xaml
    /// </summary>
    public partial class Find : Page
    {
        public Find()
        {
            InitializeComponent();
            DataContext = new FindViewModel();
        }
        public void NavigateToFind(string? searchText = null, DateTime? selectedDate = null, int? selectedEmotionId = null)
        {
            FindEntities.Navigate(new findEntities(searchText, selectedDate, selectedEmotionId));
        }
        public void NavigateToBack()
        {
            FindEntities.Content = null;
        }

      
    }
}
