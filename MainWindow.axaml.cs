using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Globalization;
using System.IO;
using System.Net;

namespace StudyPractice_C7124K_AskarovTest;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoadSettingsFromFile();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        // 1. Чтение текста из полей ввода
        string? textA = InputA.Text;
        string? textB = InputB.Text;

        // 2. Проверка на пустые поля
        if (string.IsNullOrWhiteSpace(textA) || string.IsNullOrWhiteSpace(textB))
        {
            ShowError("Заполните все текстовые поля ввода!");
            return;
        }

        // Замена точки на запятую для поддержки обоих десятичных разделителей
        textA = textA.Replace(',', '.');
        textB = textB.Replace(',', '.');

        // 3. Безопасное числовое преобразование (double.TryParse)
        if (!double.TryParse(textA, NumberStyles.Any,
                CultureInfo.InvariantCulture, out double sideA))
        {
            ShowError("Значение стороны A должно быть корректным числом!");
            return;
        }

        if (!double.TryParse(textB, NumberStyles.Any,
                CultureInfo.InvariantCulture, out double sideB))
        {
            ShowError("Значение стороны B должно быть корректным числом!");
            return;
        }

        // 4. Проверка предметных условий (длина и ширина должны быть > 0)
        if (sideA <= 0 || sideB <= 0)
        {
            ShowError("Длина и ширина прямоугольника должны быть больше 0!");
            return;
        }

        // 5. Выполнение вычислений в зависимости от выбранной радиокнопки
        double result = 0;
        string unit = "";

        if (RadioArea.IsChecked == true)
        {
            result = sideA * sideB;
            unit = "кв. см";
        }
        else if (RadioPerimeter.IsChecked == true)
        {
            result = 2 * (sideA + sideB);
            unit = "см";
        }

        // 6. Учёт дополнительного условия - (CheckBox)
        if (CheckRound.IsChecked == true)
        {
            result = Math.Round(result);
        }

        // 7. Вывод успешного результата
        ResultText.Foreground = Brushes.Green;
        ResultText.Text = $"Успешно! Результат: {result:F2} {unit}";
    }

    // Вспомогательный метод вывода ошибки и сброса результата
    private void ShowError(string message)
    {
        ResultText.Foreground = Brushes.Red;
        ResultText.Text = $"Ошибка: {message}";
    }

    private void MenuClear_Click(object? sender, RoutedEventArgs e)
    {
        InputA.Text = string.Empty;
        InputB.Text = string.Empty;
        RadioArea.IsChecked = true;
        CheckRound.IsChecked = false;
        ResultText.Foreground = Brushes.Blue;
        ResultText.Text = "Поля очищены. Введите новые данные.";
    }



    private void ToggleToolBar_Click(object? sender, RoutedEventArgs e)
    {
        // Переключение видимости панели инструментов
        ToolBarPanel.IsVisible = !ToolBarPanel.IsVisible;
    }

    private void MenuExit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void MenuAbout_Click(object? sender, RoutedEventArgs e)
    {
        var aboutWin = new AboutWindow();
        await aboutWin.ShowDialog(this);
    }


    // Метод вызова окна настроек из главного меню
    private async void MenuSettings_Click(object? sender, RoutedEventArgs e)
    {
        var settingsWin = new SettingsWindow();
        await settingsWin.ShowDialog(this); // Модальный вызов

        if (settingsWin.IsApplied)
        {
            // Применяем параметры к главному окну
            ApplyWindowSettings(settingsWin.SelectedWidth,
                settingsWin.SelectedBgColor);

            // Сохраняем в файл settings.txt
            SaveSettingsToFile(settingsWin.SelectedWidth,
                settingsWin.SelectedBgColor);
        }
    }

    private void ApplyWindowSettings(int width, string colorName)
    {
        this.Width = width;

        if (colorName == "LightGray")
            this.Background = Brushes.LightGray;
        else
            this.Background = Brushes.White;
    }

    private void SaveSettingsToFile(int width, string colorName)
    {
        try
        {
            using var writer = new StreamWriter("settings.txt", append: false);
            writer.WriteLine($"{width};{colorName}");
        }
        catch (Exception ex)
        {
            ShowError($"Ошибка сохранения настроек: {ex.Message}");
        }
    }

    // Загрузка настроек при старте приложения (вызывается в конструкторе MainWindow)
    private void LoadSettingsFromFile()
    {
        if (!File.Exists("settings.txt"))
            return; // Если файла нет, остаются значения по умолчанию

        try
        {
            using var reader = new StreamReader("settings.txt");
            string? line = reader.ReadLine();

            if (!string.IsNullOrWhiteSpace(line))
            {
                string[] parts = line.Split(';');

                if (parts.Length == 2 && int.TryParse(parts[0], out int w))
                {
                    ApplyWindowSettings(w, parts[1]);
                }
            }
        }
        catch
        {
            // Игнорируем поврежденный файл
        }
    }
}
