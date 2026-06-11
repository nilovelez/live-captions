using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LiveCaptions.Helpers;
using LiveCaptions.ViewModels;

namespace LiveCaptions;

public partial class MainWindow : Window
{
    private WindowStyle _previousWindowStyle;
    private WindowState _previousWindowState;
    private ResizeMode _previousResizeMode;
    private bool _previousTopmost;
    private Cursor _previousCursor = Cursors.Arrow;

    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is MainViewModel oldVm)
            oldVm.PropertyChanged -= OnViewModelPropertyChanged;

        if (e.NewValue is MainViewModel newVm)
            newVm.PropertyChanged += OnViewModelPropertyChanged;
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.IsFullScreen) && sender is MainViewModel vm)
            ApplyFullScreen(vm.IsFullScreen);
    }

    private void ApplyFullScreen(bool enable)
    {
        if (enable)
        {
            _previousWindowStyle = WindowStyle;
            _previousWindowState = WindowState;
            _previousResizeMode = ResizeMode;
            _previousTopmost = Topmost;

            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowState = WindowState.Maximized;
            Topmost = true;

            _previousCursor = Cursor;
            Cursor = Cursors.None;
            ForceCursor = true;
        }
        else
        {
            ForceCursor = false;
            Cursor = _previousCursor;

            Topmost = _previousTopmost;
            WindowStyle = _previousWindowStyle;
            ResizeMode = _previousResizeMode;
            WindowState = _previousWindowState;
        }
    }

    private void AudioInputDescription_Click(object sender, MouseButtonEventArgs e)
    {
        WindowsSettingsHelper.OpenSoundSettings();
        e.Handled = true;
    }

    // Double-click subtitle area to toggle full-screen (common live-caption UX).
    private void SubtitleArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2 && DataContext is MainViewModel vm)
            vm.ToggleFullScreenCommand.Execute(null);
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (DataContext is not MainViewModel vm)
            return;

        if (e.Key == Key.Escape && vm.IsFullScreen)
        {
            vm.ToggleFullScreenCommand.Execute(null);
            e.Handled = true;
            return;
        }

        if (Keyboard.Modifiers != ModifierKeys.None || IsComboBoxDropDownOpen(e.OriginalSource))
            return;

        switch (e.Key)
        {
            case Key.S:
                if (vm.StartCommand.CanExecute(null))
                    vm.StartCommand.Execute(null);
                else if (vm.StopCommand.CanExecute(null))
                    vm.StopCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.D:
                if (vm.ClearCommand.CanExecute(null))
                    vm.ClearCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.F:
            case Key.F11:
                vm.ToggleFullScreenCommand.Execute(null);
                e.Handled = true;
                break;
        }
    }

    private static bool IsComboBoxDropDownOpen(object? source)
    {
        if (source is not DependencyObject element)
            return false;

        while (element != null)
        {
            if (element is ComboBox { IsDropDownOpen: true })
                return true;

            element = VisualTreeHelper.GetParent(element);
        }

        return false;
    }
}
