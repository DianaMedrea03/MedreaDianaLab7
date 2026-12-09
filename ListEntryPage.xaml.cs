using MedreaDianaLab7.Data;
using MedreaDianaLab7.Models;

namespace MedreaDianaLab7;

public partial class ListEntryPage : ContentPage
{
    private readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        this.database = database;
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshListsAsync();
    }

    private async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await RefreshListsAsync();
    }

    private async Task RefreshListsAsync()
    {
        string text = searchBar.Text ?? string.Empty;
        var lists = await database.SearchShopListsAsync(text);

        // Afișăm rezultatele doar dacă textul căutat este încă același.
        if (text == (searchBar.Text ?? string.Empty))
            collectionView.ItemsSource = lists;
    }

    private async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}