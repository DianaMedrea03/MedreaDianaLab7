using MedreaDianaLab7.Data;
using MedreaDianaLab7.Models;
using Microsoft.Maui.Controls.PlatformConfiguration.WindowsSpecific;

namespace MedreaDianaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    private int searchVersion;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadListsAsync(searchBar.Text);
    }

    // Sarcina 1 - Căutarea listelor pe server
    private async Task LoadListsAsync(string? text)
    {
        int version = ++searchVersion;

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            List<ShopList> lists;

            if (string.IsNullOrWhiteSpace(text))
            {
                lists = await service.GetShopListsAsync();
            }
            else
            {
                lists = await service.SearchShopListsAsync(text.Trim());
            }

            if (version == searchVersion)
            {
                collectionView.ItemsSource = lists;
            }
        }
        catch (TaskCanceledException)
        {
            if (version == searchVersion)
            {
                await DisplayAlertAsync("Eroare",
                    "Serverul nu răspunde. Timpul de așteptare a expirat.", "OK");
            }
        }
        catch (HttpRequestException)
        {
            if (version == searchVersion)
            {
                await DisplayAlertAsync("Eroare",
                    "Nu se poate realiza conexiunea cu serverul.", "OK");
            }
        }
    }

    private async void OnSearchTextChanged(object? sender,
        TextChangedEventArgs e)
    {
        await LoadListsAsync(e.NewTextValue);
    }

    // Sarcina 3 - Reîmprospătarea listei
    private async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await LoadListsAsync(searchBar.Text);
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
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