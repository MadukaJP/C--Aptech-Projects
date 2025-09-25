using System.Collections.ObjectModel;
using System.ComponentModel;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Data;
using CommunityToolkit.Mvvm.Input;
using System;
using Avalonia.Threading;

namespace AvaloniaApplication1.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly BookDatabase _db;
    private string _title = string.Empty;
    private ObservableCollection<Book> _books = new ObservableCollection<Book>();

    public ObservableCollection<Book> Books
    {
        get => _books;
        set
        {
            _books = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Books)));
        }
    }
    
    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
        }
    }

    public RelayCommand SaveCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainWindowViewModel()
    {
        _db = new BookDatabase();
        SaveCommand = new RelayCommand(SaveBook);
        LoadBooks();
    }

    private void SaveBook()
    {
        if (!string.IsNullOrWhiteSpace(Title))
        {
            _db.AddBook(Title);
            Title = string.Empty;
            LoadBooks(); 
        }
    }

    private void LoadBooks()
    {
        Books.Clear();
        var booksFromDb = _db.GetBooks();
        foreach (var book in booksFromDb)
        {
            Books.Add(book);
        }
        
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Books)));
    }
}