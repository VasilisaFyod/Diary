using Kursovai.Model;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Kursovai
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static User CurrentUser { get; private set; }
        public static void SetCurrentUser(User user)
        {
            CurrentUser = user;
        }
        public static void ClearCurrentUser()
        {
            CurrentUser = null;
        }
    }

}
