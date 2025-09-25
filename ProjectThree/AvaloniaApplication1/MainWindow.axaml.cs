using System;
using Avalonia.Controls;
using AvaloniaApplication1.ViewModels;
using System.Diagnostics;

namespace AvaloniaApplication1;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
        
        if (DataContext is MainWindowViewModel vm)
        {
            Debug.WriteLine($"ViewModel created with {vm.Books.Count} books");
        }
    }
}
