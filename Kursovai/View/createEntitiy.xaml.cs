using Kursovai.Model;
using Kursovai.ViewModel.CreateEntityViewModel;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Kursovai.ViewModel.Navigation;
using System.Windows.Media;

namespace Kursovai
{
    public partial class createEntitiy : Page
    {
        private readonly Frame _parentFrame;

        public createEntitiy(Frame parentFrame, DateTime selectedDate)
        {
            InitializeComponent();
            _parentFrame = parentFrame;
            var navigationService = new NavigationService(_parentFrame);

            DataContext = new CreateEntityViewModel(navigationService, richTextBox, selectedDate);

            InitializeContextMenus();

            richTextBox.TextChanged += RichTextBox_TextChanged;
            richTextBox.SelectionChanged += RichTextBox_SelectionChanged;
        }
        public createEntitiy(Frame parentFrame, Entry entry)
        {
            InitializeComponent();
            _parentFrame = parentFrame;
            var navigationService = new NavigationService(_parentFrame);

            DataContext = new CreateEntityViewModel(navigationService, richTextBox, entry);

            InitializeContextMenus();
            richTextBox.TextChanged += RichTextBox_TextChanged;
            richTextBox.SelectionChanged += RichTextBox_SelectionChanged;
        }
        private void InitializeContextMenus()
        {
            var colorMenu = new ContextMenu();
            var colorCombo = new ComboBox
            {
                ItemsSource = (System.Windows.Media.Color[])Resources["AvailableColors"],
                ItemTemplate = (DataTemplate)Resources["ColorItemTemplate"],
                Style = (Style)Resources["ColorPickerStyle"]
            };
            colorCombo.SelectionChanged += ColorPicker_SelectionChanged;
            colorMenu.Items.Add(colorCombo);
            ColorButton.ContextMenu = colorMenu;

            var sizeMenu = new ContextMenu();
            var sizeTextBox = new TextBox
            {
                Style = (Style)Resources["FontSizeTextBoxStyle"],
                Text = "12"
            };
            sizeTextBox.PreviewTextInput += FontSizeTextBox_PreviewTextInput;
            sizeTextBox.LostFocus += FontSizeTextBox_LostFocus;
            sizeMenu.Items.Add(sizeTextBox);
            SizeButton.ContextMenu = sizeMenu;
        }

        private void ColorButton_Click(object sender, RoutedEventArgs e)
        {
            ColorButton.ContextMenu.IsOpen = true;
        }

        private void SizeButton_Click(object sender, RoutedEventArgs e)
        {
            SizeButton.ContextMenu.IsOpen = true;
        }

        private void RichTextBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is CreateEntityViewModel vm)
            {
                vm.LoadFormatting();
            }
        }

        private void RichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is CreateEntityViewModel vm)
            {
                vm.SetContentFromRichTextBox(richTextBox.Document);
            }
        }

        private void ColorPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox &&
                comboBox.SelectedItem is Color selectedColor &&
                DataContext is CreateEntityViewModel vm)
            {
                vm.ApplyTextColor(selectedColor);
                ColorButton.ContextMenu.IsOpen = false;
            }
        }

        private void FontSizeTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0) && e.Text != ".")
            {
                e.Handled = true;
            }
        }

        private void FontSizeTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox &&
                double.TryParse(textBox.Text, out double size) &&
                DataContext is CreateEntityViewModel vm)
            {
                vm.ApplyFontSize(size);
                SizeButton.ContextMenu.IsOpen = false;
            }
        }
    }
}