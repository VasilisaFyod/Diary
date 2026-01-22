using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Kursovai.ViewModel.Navigation
{
    public interface INavigationService
    {
        void NavigateTo(string pageKey);
    }
}
