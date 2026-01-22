using Kursovai.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace Kursovai.ViewModel.FindEntitiesViewModel
{
    public class FindEntitesViewModel:ViewModelBase
    {
        private User _currentUser;
        private DateTime? _selectedDate;
        private int? _selectedEmotionId;
        private string _searchText;
        private readonly DiaryContext _context;
        private bool _hasEntries;
        private string _emotionImagePath;
        public int? SelectedEmotionId
        {
            get => _selectedEmotionId;
            set
            {
                _selectedEmotionId = value;
                OnPropertyChanged(nameof(SelectedEmotionId));
                LoadEntries();
            }
        }

        public string? SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                LoadEntries();
            }
        }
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
        public DateTime? SelectedDate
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
        public ICommand CreateNewEntryCommand { get; }
        public ICommand EditEntryCommand { get; }
        public ICommand BackCommand { get; }
        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }
        public FindEntitesViewModel(string? searchText = null, DateTime? selectedDate = null, int? selectedEmotionId = null)
        {
            if (App.CurrentUser == null)
                throw new InvalidOperationException("Пользователь не аутентифицирован");

            _context = new DiaryContext();
            CurrentUser = App.CurrentUser;
            SearchText = searchText; 
            SelectedEmotionId = selectedEmotionId;
            SelectedDate = selectedDate;
            EditEntryCommand = new RelayCommand<DiaryEntry>(EditEntry);
            BackCommand = new RelayCommand(OnBack);
            LoadEntries();
        }
        private void OnBack()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow &&
                mainWindow.MainFrame.Content is Find findPage)
            {
                findPage.NavigateToBack();
            }
        }
        private List<Entry> PerformSearch(IQueryable<Entry> baseQuery)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                return baseQuery
                    .OrderBy(e => e.CreatedAt)
                    .ToList();
            }

            var searchQuery = NormalizeSearchText(SearchText);

            return baseQuery
                .AsEnumerable()
                .Where(e =>
                {
                    try
                    {
                        var decrypted = EncryptionHelper.Decrypt(e.Content);
                        var normalizedContent = NormalizeSearchText(decrypted);
                        return ContainsAllWords(normalizedContent, searchQuery);
                    }
                    catch
                    {
                        return false;
                    }
                })
                .OrderBy(e => e.CreatedAt)
                .ToList();
        }

        private string NormalizeSearchText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = Regex.Replace(text, @"[^\w\s]", " ");

            text = Regex.Replace(text, @"\s+", " ");

            return text.Trim().ToLowerInvariant();
        }

        private bool ContainsAllWords(string content, string searchQuery)
        {
            if (string.IsNullOrWhiteSpace(content) || string.IsNullOrWhiteSpace(searchQuery))
                return false;

            var contentWords = content.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var searchWords = searchQuery.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            return searchWords.All(word =>
                contentWords.Any(cw => cw.Equals(word)));
        }
        private void LoadEntries()
        {
            Entries.Clear();

            try
            {
                var baseQuery = _context.Entries
                    .Where(e => e.UserId == CurrentUser.UserId)
                    .Where(e => !SelectedDate.HasValue || e.CreatedAt.Date == SelectedDate.Value.Date)
                    .Where(e => !SelectedEmotionId.HasValue || e.EmotionId == SelectedEmotionId.Value)
                    .Include(e => e.Emotion);

                var entries = PerformSearch(baseQuery);
                HasEntries = entries.Any();

                foreach (var entry in entries)
                {
                    string previewText = GetPreviewText(entry.DecryptedContent);
                    Entries.Add(new DiaryEntry
                    {
                        EntryId = entry.EntryId,
                        CreatedTime = entry.CreatedAt,
                        PreviewText = previewText,
                        EmotionImagePath = entry.Emotion?.ImagePath,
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
