using Kursovai.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace Kursovai.ViewModel.FindViewModel
{
    public class FindViewModel : ViewModelBase
    {
        private readonly DiaryContext _context;
        private DateTime? _selectedDate;
        private int? _selectedEmotionId;
        private string _searchText;
       

        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(SelectedDate));
            }
        }

        public int? SelectedEmotionId
        {
            get => _selectedEmotionId;
            set
            {
                _selectedEmotionId = value;
                OnPropertyChanged(nameof(SelectedEmotionId));
            }
        }

        public string? SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
            }
        }

       
        public ICommand SelectEmotionCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand EditEntryCommand { get; }
        public FindViewModel()
        {
            SearchCommand = new RelayCommand(SearchEntries);
            SelectEmotionCommand = new RelayCommand<int?>(emotionId =>
            {
                SelectedEmotionId = emotionId;
            });
        }

        private async void SearchEntries()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow &&
                mainWindow.MainFrame.Content is Find findPage)
            {
                findPage.NavigateToFind(SearchText, SelectedDate, SelectedEmotionId);
            }
        }
    }
}

