using MedreaDianaLab7.Data;
using MedreaDianaLab7.Models;

namespace MedreaDianaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    private List<ShopList> lists = new();

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            lists = await service.GetShopListsAsync();
            FilterLists(searchBar.Text);
        }
        catch (TaskCanceledException)
        {
            await DisplayAlertAsync("Eroare",
                "Serverul nu răspunde. Timpul de așteptare a expirat.", "OK");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync("Eroare",
                "Nu se poate realiza conexiunea cu serverul.", "OK");
        }
    }

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        FilterLists(e.NewTextValue);
    }

    private void FilterLists(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            collectionView.ItemsSource = lists;
            return;
        }

        collectionView.ItemsSource = lists
            .Where(s => s.Description.Contains(text,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    async void OnSelectionChanged(object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }
}