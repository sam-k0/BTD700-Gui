using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Btd700Ctl.Gui;

public partial class ErrorWindow : Window
{
    public ErrorWindow(string message)
    {
        InitializeComponent();
        ErrorMessage.Text = message;
    }

    private void OnOkClicked(object? sender, RoutedEventArgs e) => Close();
}
