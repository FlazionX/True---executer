using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace TRUE;

public partial class MainWindow : Window
{
    private readonly GridPage[] _pages;
    private string _activePage = "Dashboard";

    public MainWindow()
    {
        InitializeComponent();
        _pages = new[]
        {
            new GridPage("Dashboard", DashboardPage, DashboardNav),
            new GridPage("Execute", ExecutePage, ExecuteNav),
            new GridPage("Scripts", ScriptsPage, ScriptsNav),
            new GridPage("Settings", SettingsPage, SettingsNav)
        };
        SetActiveNavigation(DashboardNav);
        CodeEditor.Text = "-- Welcome to TRUE\n-- Your Luau workspace";
        UpdateLineNumbers();
    }

    private void Navigate(string name)
    {
        var target = _pages.First(p => p.Name == name);
        foreach (var page in _pages)
            page.View.Visibility = page.Name == name ? Visibility.Visible : Visibility.Collapsed;

        _activePage = name;
        ResetNavigation();
        if (AnimationsToggle?.IsChecked == true)
        {
            target.View.Opacity = 0;
            target.View.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(160))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            });
        }
    }

    private void SetActiveNavigation(System.Windows.Controls.Button active)
    {
        active.Background = new SolidColorBrush(Color.FromRgb(39, 39, 39));
        active.Foreground = Brushes.White;
    }

    private void ResetNavigation()
    {
        foreach (var page in _pages)
        {
            page.Button.ClearValue(BackgroundProperty);
            page.Button.Foreground = new SolidColorBrush(Color.FromRgb(167, 167, 167));
        }
        SetActiveNavigation(_pages.First(p => p.Name == _activePage).Button);
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e) => Navigate("Dashboard");
    private void Execute_Click(object sender, RoutedEventArgs e) => Navigate("Execute");
    private void Scripts_Click(object sender, RoutedEventArgs e) => Navigate("Scripts");
    private void Settings_Click(object sender, RoutedEventArgs e) => Navigate("Settings");

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Maximize_Click(object sender, RoutedEventArgs e) { }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Website_Click(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = "https://github.com/FlazionX/True---executer",
            UseShellExecute = true
        });
    }

    private void CodeEditor_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) => UpdateLineNumbers();

    private void UpdateLineNumbers()
    {
        if (CodeEditor is null || LineNumbers is null) return;
        LineNumbers.Text = string.Join(Environment.NewLine, Enumerable.Range(1, Math.Max(1, CodeEditor.LineCount)));
    }

    private void OpenScript_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Luau scripts (*.lua;*.luau)|*.lua;*.luau|Text files (*.txt)|*.txt|All files (*.*)|*.*" };
        if (dialog.ShowDialog() == true) CodeEditor.Text = File.ReadAllText(dialog.FileName);
    }

    private void SaveScript_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "Luau script (*.luau)|*.luau|Lua script (*.lua)|*.lua|Text file (*.txt)|*.txt", DefaultExt = ".luau" };
        if (dialog.ShowDialog() == true) File.WriteAllText(dialog.FileName, CodeEditor.Text);
    }

    private void Clear_Click(object sender, RoutedEventArgs e) => CodeEditor.Clear();

    private sealed record GridPage(string Name, System.Windows.Controls.Grid View, System.Windows.Controls.Button Button);
}