using Kursovai.ViewModel;
using System.Windows;
using System.Windows.Controls;
namespace Kursovai
{
    /// <summary>
    /// Логика взаимодействия для Calendar.xaml
    /// </summary>
    public partial class Calendar : Page
    {
        public Calendar()
        {
            InitializeComponent();
            DataContext = new CalendarViewModel();
        }

    }
}
