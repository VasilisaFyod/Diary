using Kursovai.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows;
using System.Windows.Input;
using Kursovai.ViewModel.Navigation;
using System.Windows.Media;
using System.Windows.Controls;
using System.IO;
using System.Collections.ObjectModel;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Kursovai.View;

namespace Kursovai.ViewModel.CreateEntityViewModel
{
    public partial class CreateEntityViewModel : ViewModelBase
    {
        private string _entryContent;
        private int? _selectedEmotionId;
        private string? _successMessage;
        private DateTime _entryDate;
        private User _currentUser;
        private bool _isBold;
        private bool _isItalic;
        private bool _isUnderline;
        private bool _isFontSizeMenuOpen;
        private bool _isColorMenuOpen;
        private double _fontSize = 12;
        private ObservableCollection<ImageItem> _images = new ObservableCollection<ImageItem>();
        private Color _selectedColor = Colors.Black;
        private Entry _currentEntry;
        private bool _isEditMode;

        public Entry CurrentEntry
        {
            get => _currentEntry;
            set
            {
                _currentEntry = value;
                OnPropertyChanged(nameof(CurrentEntry));
            }
        }
        public int? SelectedEmotionId
        {
            get => _selectedEmotionId;
            set
            {
                if (_selectedEmotionId == value)
                {
                    _selectedEmotionId = null;
                }
                else
                {
                    _selectedEmotionId = value;
                }
                OnPropertyChanged(nameof(SelectedEmotionId));
            }
        }

        public string EntryContent
        {
            get => _entryContent;
            set
            {
                _entryContent = value;
                OnPropertyChanged(nameof(EntryContent));
            }
        }

        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }

        public string? SuccessMessage
        {
            get => _successMessage;
            set
            {
                _successMessage = value;
                OnPropertyChanged(nameof(SuccessMessage));
            }
        }

        public bool IsBold
        {
            get => _isBold;
            set
            {
                _isBold = value;
                OnPropertyChanged(nameof(IsBold));
                ApplyFormatting();
            }
        }

        public bool IsItalic
        {
            get => _isItalic;
            set
            {
                _isItalic = value;
                OnPropertyChanged(nameof(IsItalic));
                ApplyFormatting();
            }
        }

        public bool IsUnderline
        {
            get => _isUnderline;
            set
            {
                _isUnderline = value;
                OnPropertyChanged(nameof(IsUnderline));
                ApplyFormatting();
            }
        }

        public bool IsFontSizeMenuOpen
        {
            get => _isFontSizeMenuOpen;
            set
            {
                _isFontSizeMenuOpen = value;
                OnPropertyChanged(nameof(IsFontSizeMenuOpen));
            }
        }

        public bool IsColorMenuOpen
        {
            get => _isColorMenuOpen;
            set
            {
                _isColorMenuOpen = value;
                OnPropertyChanged(nameof(IsColorMenuOpen));
            }
        }

        public double FontSize
        {
            get => _fontSize;
            set
            {
                _fontSize = value;
                OnPropertyChanged(nameof(FontSize));
                ApplyFontSize(value);
                IsFontSizeMenuOpen = false;
            }
        }

        public Color SelectedColor
        {
            get => _selectedColor;
            set
            {
                _selectedColor = value;
                OnPropertyChanged(nameof(SelectedColor));
                ApplyTextColor(value);
                IsColorMenuOpen = false;
            }
        }
        public ObservableCollection<ImageItem> Images
        {
            get => _images;
            set
            {
                _images = value;
                OnPropertyChanged(nameof(Images));
            }
        }
        public ICommand SelectEmotionCommand { get; }
        public ICommand ToggleBoldCommand { get; }
        public ICommand ToggleItalicCommand { get; }
        public ICommand ToggleUnderlineCommand { get; }
        public ICommand SaveEntryCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand ApplyColorCommand { get; }
        public ICommand ApplyFontSizeCommand { get; }
        public ICommand ShowColorPickerCommand { get; }
        public ICommand ShowFontSizePickerCommand { get; }
        public ICommand OpenColorMenuCommand { get; }
        public ICommand OpenFontSizeMenuCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand RemoveImageCommand { get; }
        public ICommand OpenImageCommand { get; }

        private readonly INavigationService _navigationService;
        private RichTextBox _richTextBox;

        public CreateEntityViewModel(INavigationService navigationService,
                               RichTextBox richTextBox,
                               DateTime selectedDate) : this(navigationService, richTextBox)
        {
            _entryDate = selectedDate;
            _isEditMode = false;
        }

        public CreateEntityViewModel(INavigationService navigationService,
                                   RichTextBox richTextBox,
                                   Entry entry) : this(navigationService, richTextBox)
        {
            CurrentEntry = entry;
            _entryDate = entry.CreatedAt;
            _isEditMode = true;
            LoadEntry(entry);
        }
        public CreateEntityViewModel(INavigationService navigationService, RichTextBox richTextBox)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            _richTextBox = richTextBox ?? throw new ArgumentNullException(nameof(richTextBox));

            if (App.CurrentUser == null)
                throw new InvalidOperationException("Пользователь не аутентифицирован");

            CurrentUser = App.CurrentUser;
            ApplyColorCommand = new RelayCommand<Color>(color =>
            {
                ApplyTextColor(color);
                IsColorMenuOpen = false;
            });

            ApplyFontSizeCommand = new RelayCommand<double>(size =>
            {
                ApplyFontSize(size);
                IsFontSizeMenuOpen = false;
            });

            ToggleBoldCommand = new RelayCommand(() => IsBold = !IsBold);
            ToggleItalicCommand = new RelayCommand(() => IsItalic = !IsItalic);
            ToggleUnderlineCommand = new RelayCommand(() => IsUnderline = !IsUnderline);
            SaveEntryCommand = new RelayCommand(OnSaveEntry);
            BackCommand = new RelayCommand(OnBack);
            ShowColorPickerCommand = new RelayCommand(() => IsColorMenuOpen = true);
            ShowFontSizePickerCommand = new RelayCommand(() => IsFontSizeMenuOpen = true);
            OpenColorMenuCommand = new RelayCommand(() => IsColorMenuOpen = true);
            OpenFontSizeMenuCommand = new RelayCommand(() => IsFontSizeMenuOpen = true);
            OpenImageCommand = new RelayCommand<ImageItem>(OpenImage);
            _richTextBox.SelectionChanged += (s, e) => LoadFormatting();

            SelectEmotionCommand = new RelayCommand<int?>(emotionId =>
            {
                SelectedEmotionId = emotionId;
            });
            AddImageCommand = new RelayCommand(AddImages);
            RemoveImageCommand = new RelayCommand<ImageItem>(RemoveImage);
        }
        public void OnBack()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateToMain();
            }
        }
        private void OpenImage(ImageItem image)
        {
            if (image?.ImageSource == null) return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                var viewer = new ImageSelect(image.ImageSource);
                viewer.ShowDialog();
            });
        }
        public void ApplyTextColor(Color color)
        {
            if (_richTextBox == null) return;

            var selection = _richTextBox.Selection;
            if (selection.IsEmpty)
            {
                selection.Select(_richTextBox.Document.ContentStart, _richTextBox.Document.ContentEnd);
            }

            selection.ApplyPropertyValue(TextElement.ForegroundProperty, new SolidColorBrush(color));
            IsColorMenuOpen = false;
        }

        public void ApplyFontSize(double size)
        {
            if (_richTextBox == null || size <= 0) return;

            var selection = _richTextBox.Selection;
            if (selection.IsEmpty)
            {
                selection.Select(_richTextBox.Document.ContentStart, _richTextBox.Document.ContentEnd);
            }

            selection.ApplyPropertyValue(TextElement.FontSizeProperty, size);
            IsFontSizeMenuOpen = false;
        }

        private void ApplyFormatting()
        {
            if (_richTextBox == null) return;

            var selection = _richTextBox.Selection;
            if (selection.IsEmpty) return;

            selection.ApplyPropertyValue(TextElement.FontWeightProperty,
                IsBold ? FontWeights.Bold : FontWeights.Normal);
            selection.ApplyPropertyValue(TextElement.FontStyleProperty,
                IsItalic ? FontStyles.Italic : FontStyles.Normal);
            selection.ApplyPropertyValue(Inline.TextDecorationsProperty,
                IsUnderline ? TextDecorations.Underline : null);
        }

        public void LoadFormatting()
        {
            if (_richTextBox == null || _richTextBox.Selection.IsEmpty) return;

            var fontWeight = _richTextBox.Selection.GetPropertyValue(TextElement.FontWeightProperty);
            var fontStyle = _richTextBox.Selection.GetPropertyValue(TextElement.FontStyleProperty);
            var textDecorations = _richTextBox.Selection.GetPropertyValue(Inline.TextDecorationsProperty);

            IsBold = fontWeight != DependencyProperty.UnsetValue && (FontWeight)fontWeight == FontWeights.Bold;
            IsItalic = fontStyle != DependencyProperty.UnsetValue && (FontStyle)fontStyle == FontStyles.Italic;
            IsUnderline = textDecorations != DependencyProperty.UnsetValue &&
                         ((TextDecorationCollection)textDecorations).Contains(TextDecorations.Underline[0]);
        }

        public void SetContentFromRichTextBox(FlowDocument document)
        {
            TextRange textRange = new TextRange(document.ContentStart, document.ContentEnd);
            EntryContent = textRange.Text;
        }
        private void AddImages()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                foreach (var filePath in openFileDialog.FileNames)
                {
                    try
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(filePath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();

                        Images.Add(new ImageItem(bitmap, filePath));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
                    }
                }
            }
        }

        private void RemoveImage(ImageItem image)
        {
            if (image == null) return;

            try
            {
                Images.Remove(image);

                if (_currentEntry != null && _currentEntry.Media != null)
                {
                    var mediaToRemove = _currentEntry.Media.FirstOrDefault(m =>
                        m.Url == image.FilePath ||
                        (m.ImageData != null && image.ImageData != null &&
                         m.ImageData.SequenceEqual(image.ImageData)));

                    if (mediaToRemove != null)
                    {
                        using (var context = new DiaryContext())
                        {
                            context.Media.Remove(mediaToRemove);
                            context.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении изображения: {ex.Message}");
            }
        }
        private async Task SaveImagesToDatabase(int entryId)
        {
            using (var context = new DiaryContext())
            {
                foreach (var image in Images)
                {
                    byte[] imageBytes;

                    try
                    {
                        if (!File.Exists(image.FilePath))
                        {
                            if (image.ImageSource is BitmapImage bitmapImage && bitmapImage.StreamSource != null)
                            {
                                using (var memoryStream = new MemoryStream())
                                {
                                    bitmapImage.StreamSource.CopyTo(memoryStream);
                                    imageBytes = memoryStream.ToArray();
                                }
                            }
                            else
                            {
                                Debug.WriteLine($"Файл не найден: {image.FilePath}");
                                continue;
                            }
                        }
                        else
                        {
                            using (var stream = new FileStream(image.FilePath, FileMode.Open, FileAccess.Read))
                            {
                                imageBytes = new byte[stream.Length];
                                await stream.ReadAsync(imageBytes, 0, (int)stream.Length);
                            }
                        }

                        var media = new Medium
                        {
                            EntryId = entryId,
                            Type = "image",
                            Url = Path.GetFileName(image.FilePath),
                            ImageData = imageBytes,
                            CreatedAt = DateTime.Now
                        };

                        context.Media.Add(media);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Ошибка сохранения изображения: {ex.Message}");
                        continue;
                    }
                }
                await context.SaveChangesAsync();
            }
        }
        private async void OnSaveEntry()
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Для создания записи необходимо войти в систему",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(EntryContent))
            {
                MessageBox.Show("Запись не может быть пустой",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new DiaryContext())
                {
                    Entry entryToSave;

                    if (_isEditMode)
                    {
                        entryToSave = context.Entries
                   .Include(e => e.Media)
                   .FirstOrDefault(e => e.EntryId == _currentEntry.EntryId);

                        if (entryToSave == null) return;

                        entryToSave.EmotionId = SelectedEmotionId;
                        entryToSave.UpdatedAt = DateTime.Now;

                        using (var stream = new MemoryStream())
                        {
                            var textRange = new TextRange(_richTextBox.Document.ContentStart,
                                                        _richTextBox.Document.ContentEnd);
                            textRange.Save(stream, DataFormats.Xaml);
                            entryToSave.DecryptedContent = Encoding.UTF8.GetString(stream.ToArray());
                        }

                    }
                    else
                    {
                        entryToSave = new Entry
                        {
                            UserId = App.CurrentUser.UserId,
                            CreatedAt = _entryDate
                        };
                        context.Entries.Add(entryToSave);
                    }

                    entryToSave.EmotionId = SelectedEmotionId;
                    entryToSave.UpdatedAt = DateTime.Now;

                    using (var stream = new MemoryStream())
                    {
                        var textRange = new TextRange(_richTextBox.Document.ContentStart,
                                                    _richTextBox.Document.ContentEnd);
                        textRange.Save(stream, DataFormats.Xaml);
                        entryToSave.DecryptedContent = Encoding.UTF8.GetString(stream.ToArray());
                    }

                    await context.SaveChangesAsync();

                    if (Images.Any())
                    {
                        await SaveImagesToDatabase(entryToSave.EntryId);
                    }

                    SuccessMessage = _isEditMode ? "Сохранено!" : "Создано!";
                    await Task.Delay(2000);

                    if (Application.Current.MainWindow is MainWindow mainWindow)
                    {
                        mainWindow.NavigateToMain();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении записи: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private BitmapImage LoadImageFromBytes(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
                return null;

            try
            {
                var image = new BitmapImage();
                using (var stream = new MemoryStream(imageData))
                {
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = stream;
                    image.EndInit();
                }
                return image;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка создания изображения: {ex.Message}");
                return null;
            }
        }
        public void LoadEntry(Entry entry)
        {
            if (entry == null) return;

            try
            {
                _richTextBox.Document = entry.FormattedContent;

                if (entry.Media?.Any() == true)
                {
                    Images.Clear();
                    foreach (var media in entry.Media)
                    {
                        try
                        {
                            if (media.ImageData != null && media.ImageData.Length > 0)
                            {
                                var image = LoadImageFromBytes(media.ImageData);
                                if (image != null)
                                {
                                    var imageItem = new ImageItem(image, media.Url)
                                    {
                                        ImageData = media.ImageData
                                    };
                                    Images.Add(imageItem);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"Ошибка загрузки медиа {media.Url}: {ex.Message}");
                        }
                    }
                }

                if (entry.EmotionId.HasValue)
                {
                    SelectedEmotionId = entry.EmotionId.Value;
                }

                EntryContent = new TextRange(
                    _richTextBox.Document.ContentStart,
                    _richTextBox.Document.ContentEnd).Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записи: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

