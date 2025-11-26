using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;

namespace lista_zakupow; 

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new ShoppingListViewModel();
    }
}
public class ShoppingItem : INotifyPropertyChanged
{
    private string name;
    private decimal price;
    private int quantity;

    public string Name
    {
        get => name;
        set
        {
            if (name == value)
                return;
            name = value;
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(TotalPrice));
        }
    }

    public decimal Price
    {
        get => price;
        set
        {
            if (price == value)
                return;
            price = value;
            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(TotalPrice));
        }
    }

    public int Quantity
    {
        get => quantity;
        set
        {
            if (quantity == value)
                return;
            quantity = value;
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(TotalPrice));
        }
    }

    public decimal TotalPrice => Price * Quantity;

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
public class ShoppingListViewModel : INotifyPropertyChanged
{
    public ObservableCollection<ShoppingItem> Items { get; } = new();

    private string newItemName;
    private string newItemPriceText;
    private int newItemQuantity = 1;

    public string NewItemName
    {
        get => newItemName;
        set
        {
            if (newItemName == value)
                return;
            newItemName = value;
            OnPropertyChanged(nameof(NewItemName));
        }
    }

    public string NewItemPriceText
    {
        get => newItemPriceText;
        set
        {
            if (newItemPriceText == value)
                return;
            newItemPriceText = value;
            OnPropertyChanged(nameof(NewItemPriceText));
        }
    }

    public int NewItemQuantity
    {
        get => newItemQuantity;
        set
        {
            if (newItemQuantity == value)
                return;
            newItemQuantity = value;
            OnPropertyChanged(nameof(NewItemQuantity));
        }
    }

    public decimal TotalSum => Items.Sum(i => i.TotalPrice);

    public ICommand AddItemCommand { get; }
    public ICommand RemoveItemCommand { get; }

    public ShoppingListViewModel()
    {
        Items.CollectionChanged += Items_CollectionChanged;

        AddItemCommand = new Command(AddItemFromForm);
        RemoveItemCommand = new Command<ShoppingItem>(RemoveItem);
    }

    public void AddItem(string name, decimal price, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name) || quantity <= 0 || price < 0)
            return;

        var item = new ShoppingItem
        {
            Name = name,
            Price = price,
            Quantity = quantity
        };

        Items.Add(item);
    }

    private void AddItemFromForm()
    {
        if (string.IsNullOrWhiteSpace(NewItemName))
            return;

        if (!decimal.TryParse(
                NewItemPriceText,
                NumberStyles.Any,
                CultureInfo.CurrentCulture,
                out var price))
        {
            return;
        }

        AddItem(NewItemName, price, NewItemQuantity);

        NewItemName = string.Empty;
        NewItemPriceText = string.Empty;
        NewItemQuantity = 1;
    }

    public void RemoveItem(ShoppingItem item)
    {
        if (item == null)
            return;

        if (Items.Contains(item))
            Items.Remove(item);
    }

    private void Items_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems != null)
        {
            foreach (ShoppingItem oldItem in e.OldItems)
            {
                oldItem.PropertyChanged -= Item_PropertyChanged;
            }
        }
        if (e.NewItems != null)
        {
            foreach (ShoppingItem newItem in e.NewItems)
            {
                newItem.PropertyChanged += Item_PropertyChanged;
            }
        }
        OnPropertyChanged(nameof(TotalSum));
    }
    private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ShoppingItem.TotalPrice) ||
            e.PropertyName == nameof(ShoppingItem.Price) ||
            e.PropertyName == nameof(ShoppingItem.Quantity))
        {
            OnPropertyChanged(nameof(TotalSum));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}