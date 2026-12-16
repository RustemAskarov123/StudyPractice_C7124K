using Avalonia.Controls;
using Avalonia.Interactivity;

namespace StudyPractice_C7124K_AskarovTest
{
    public partial class SettingsWindow : Window
    {
        // Публичные свойства для передачи данных в главное окно
        public int SelectedWidth { get; private set; } = 600;
        public string SelectedBgColor { get; private set; } = "White";
        public bool IsApplied { get; private set; } = false;

        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void Apply_Click(object? sender, RoutedEventArgs e)
        {
            SelectedWidth = RadioWidthWide.IsChecked == true ? 800 : 600;
            SelectedBgColor = RadioColorLightGray.IsChecked == true ? "LightGray"
                : "White";
            IsApplied = true;
            Close();
        }

        private void Cancel_Click(object? sender, RoutedEventArgs e)
        {
            IsApplied = false;
            Close();
        }
    }
}