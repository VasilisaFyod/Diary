using Kursovai.Model;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace Kursovai.ViewModel.SelectEntitiesViewModel
{
    public class SelectEntitiesViewModel : ViewModelBase
    {
        private User _currentUser;
        private DateTime _selectedDate;
        private readonly DiaryContext _context;
        public string FormattedDate => SelectedDate.ToString("d MMMM yyyy г.", new CultureInfo("ru-RU"));
        private bool _hasEntries;
        private string _emotionImagePath;
        public string EmotionImagePath
        {
            get => _emotionImagePath;
            set
            {
                _emotionImagePath = value;
                OnPropertyChanged(nameof(EmotionImagePath));
            }
        }

        public bool HasEntries
        {
            get => _hasEntries;
            set
            {
                _hasEntries = value;
                OnPropertyChanged(nameof(HasEntries));
                OnPropertyChanged(nameof(NoEntriesMessageVisibility));
            }
        }

        public Visibility NoEntriesMessageVisibility => HasEntries ? Visibility.Collapsed : Visibility.Visible;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(SelectedDate));
                LoadEntries();
            }
        }

        public ObservableCollection<DiaryEntry> Entries { get; } = new ObservableCollection<DiaryEntry>();

        public ICommand DeleteEntryCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand CreateNewEntryCommand { get; }
        public ICommand EditEntryCommand { get; }

        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }

        public SelectEntitiesViewModel(DateTime selectedDate)
        {
            if (App.CurrentUser == null)
                throw new InvalidOperationException("Пользователь не аутентифицирован");

            _context = new DiaryContext();
            CurrentUser = App.CurrentUser;

            DeleteEntryCommand = new RelayCommand<DiaryEntry>(DeleteEntry);
            BackCommand = new RelayCommand(OnBack);
            CreateNewEntryCommand = new RelayCommand(CreateNewEntry);
            EditEntryCommand = new RelayCommand<DiaryEntry>(EditEntry);

            SelectedDate = selectedDate;
            LoadEntries();
        }

        private void LoadEntries()
        {
            Entries.Clear();

            try
            {
                var entries = _context.Entries
                    .Where(e => e.UserId == CurrentUser.UserId &&
                                e.CreatedAt.Date == SelectedDate.Date)
                    .OrderBy(e => e.CreatedAt)
                    .Include(e => e.Emotion)
                    .ToList();

                HasEntries = entries.Any();

                foreach (var entry in entries)
                {
                    string previewText = GetPreviewText(entry.DecryptedContent);
                    EmotionImagePath = entry.Emotion?.ImagePath;

                    Entries.Add(new DiaryEntry
                    {
                        EntryId = entry.EntryId,
                        CreatedTime = entry.CreatedAt,
                        PreviewText = previewText,
                        EmotionImagePath = EmotionImagePath,
                        FullEntry = entry
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка загрузки записей: {ex.Message}");
                MessageBox.Show("Не удалось загрузить записи из дневника");
            }
        }

        private string GetPreviewText(string content)
        {
            if (string.IsNullOrEmpty(content))
                return "Нет содержимого";

            if (content.TrimStart().StartsWith("<"))
            {
                try
                {
                    var plainText = Regex.Replace(content, "<[^>]+>", string.Empty);
                    return plainText.Length > 50
                        ? plainText.Substring(0, 50) + "..."
                        : plainText;
                }
                catch
                {
                    return content.Length > 50
                        ? content.Substring(0, 50) + "..."
                        : content;
                }
            }

            return content.Length > 50
                ? content.Substring(0, 50) + "..."
                : content;
        }

        private async void DeleteEntry(DiaryEntry entry)
        {
            if (entry == null) return;

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить эту запись?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var dbEntry = await _context.Entries.FindAsync(entry.EntryId);
                    if (dbEntry != null)
                    {
                        _context.Entries.Remove(dbEntry);
                        await _context.SaveChangesAsync();
                        Entries.Remove(entry);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Ошибка удаления записи: {ex.Message}");
                    MessageBox.Show("Не удалось удалить запись");
                }
            }
        }

        public void OnBack()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateToCalendar();
            }
        }

        private void CreateNewEntry()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.addEntity(SelectedDate);
            }
        }

        private void EditEntry(DiaryEntry diaryEntry)
        {
            if (diaryEntry?.FullEntry == null) return;

            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                var fullEntry = _context.Entries
                    .Include(e => e.Emotion)
                    .Include(e => e.Media)
                    .FirstOrDefault(e => e.EntryId == diaryEntry.EntryId);

                if (fullEntry != null)
                {
                    mainWindow.NavigateToEditEntry(fullEntry);
                }
            }
        }
    }
}
