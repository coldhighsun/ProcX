using System.Windows;
using System.Windows.Shell;
using ProcX.App.ViewModels;
using Wpf.Ui.Controls;

namespace ProcX.App.Views;

/// <summary>
/// The settings window.
/// </summary>
public partial class SettingsWindow : FluentWindow
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsWindow"/> class.
    /// </summary>
    /// <param name="viewModel">The settings view model.</param>
    public SettingsWindow(SettingsViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        DataContext = viewModel;
        InitializeComponent();
        Loaded += OnLoaded;
    }

    /// <summary>
    /// Removes the invisible resize border of the custom title bar, so the window cannot be resized by dragging its edges.
    /// </summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event arguments.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (WindowChrome.GetWindowChrome(this) is { } chrome)
        {
            chrome.ResizeBorderThickness = new Thickness(0);
        }
    }
}
