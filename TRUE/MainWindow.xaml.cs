using Microsoft.Win32;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace TRUE;

public partial class MainWindow : Window
{
    private string? _currentFile;
    private string _activePage = "Dashboard";

    public MainWindow()
    {
        InitializeComponent();
        CodeEditor.Text = "-- Welcome to TRUE\n-- Write your Luau code here.\n\nprint(\"Hello, world!\")";
    }

    private void Window_Loaded(object sender, RoutedEventArgs e) => ShowPage("Dashboard");

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Dashboard_Click(object sender, RoutedEventArgs e) => ShowPage("Dashboard");
    private void Execute_Click(object sender, RoutedEventArgs e) => ShowPage("Execute");
    private void Scripts_Click(object sender, RoutedEventArgs e) => ShowPage("Scripts");
    private void Settings_Click(object sender, RoutedEventArgs e) => ShowPage("Settings");

    private void ShowPage(string page)
    {
        _activePage = page;
        var pages = new Dictionary<string, FrameworkElement>
        {
            ["Dashboard"] = DashboardPage, ["Execute"] = ExecutePage,
            ["Scripts"] = ScriptsPage, ["Settings"] = SettingsPage
        };
        foreach (var pair in pages)
        {
            bool active = pair.Key == page;
            pair.Value.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            pair.Value.BeginAnimation(OpacityProperty, null);
            pair.Value.Opacity = active ? 1 : 0;
            if (active && MotionToggle?.IsChecked == true)
            {
                pair.Value.Opacity = 0;
                pair.Value.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150))
                { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
            }
        }
        SetNavState(DashboardNav, page == "Dashboard");
        SetNavState(ExecuteNav, page == "Execute");
        SetNavState(ScriptsNav, page == "Scripts");
        SetNavState(SettingsNav, page == "Settings");
    }

    private static void SetNavState(System.Windows.Controls.Button button, bool active)
    {
        button.Background = active ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(41,41,41)) : System.Windows.Media.Brushes.Transparent;
        button.BorderBrush = active ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(57,57,57)) : System.Windows.Media.Brushes.Transparent;
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Luau files (*.luau;*.lua)|*.luau;*.lua|All files (*.*)|*.*" };
        if (dialog.ShowDialog() != true) return;
        try { CodeEditor.Load(dialog.FileName); _currentFile = dialog.FileName; EditorStatus.Text = System.IO.Path.GetFileName(_currentFile); ShowPage("Execute"); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "TRUE", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (_currentFile is null)
        {
            var dialog = new SaveFileDialog { Filter = "Luau files (*.luau)|*.luau|Lua files (*.lua)|*.lua", DefaultExt = ".luau" };
            if (dialog.ShowDialog() != true) return;
            _currentFile = dialog.FileName;
        }
        try { CodeEditor.Save(_currentFile); EditorStatus.Text = "Saved · " + System.IO.Path.GetFileName(_currentFile); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "TRUE", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        CodeEditor.Clear();
        _currentFile = null;
        EditorStatus.Text = "Editor cleared";
    }
}