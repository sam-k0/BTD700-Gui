using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Btd700Ctl.Gui.ViewModels;

namespace Btd700Ctl.Gui;

public partial class MainWindow : Window
{
    private const double MenuPanelWidth = 320;

    public MainWindow()
    {
        InitializeComponent();

        Opened += MainWindow_Opened;

        // start off-screen so the first open slides in like later ones
        MenuPanel.RenderTransform = new TranslateTransform(-MenuPanelWidth, 0);

        if (DataContext is MainViewModel vm)
        {
            vm.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    private async void MainWindow_Opened(object? sender, EventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            await vm.InitializeAsync();
        }
    }

    private void OnBurgerClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.IsMenuOpen = !vm.IsMenuOpen;
        }
    }

    private void OnCloseMenuClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.IsMenuOpen = false;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MainViewModel.IsMenuOpen) || MenuPanel == null)
            return;

        var open = (DataContext as MainViewModel)?.IsMenuOpen ?? false;
        MenuPanel.IsVisible = true;
        MenuPanel.RenderTransform = new TranslateTransform(open ? 0 : -MenuPanelWidth, 0);
        MenuPanel.Opacity = open ? 1 : 0;

        if (!open)
        {
            _ = HidePanelAfterDelayAsync();
        }
    }

    private async Task HidePanelAfterDelayAsync()
    {
        await Task.Delay(300);
        if (!(DataContext is MainViewModel vm && vm.IsMenuOpen) && MenuPanel != null)
        {
            MenuPanel.IsVisible = false;
            MenuPanel.Opacity = 0;
        }
    }

    private void OnScrimPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.IsMenuOpen = false;
        }
    }
}
