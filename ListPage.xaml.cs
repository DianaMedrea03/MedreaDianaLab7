using System.Net;
using MedreaDianaLab7.Data;
using MedreaDianaLab7.Models;

namespace MedreaDianaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value)
            && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete",
                "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        slist.Date = DateTime.Now;

        try
        {
            await service.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            // Sarcina 2 - Descrieri unice
            await DisplayAlertAsync("Eroare",
                "Există deja o listă cu această descriere.", "OK");
        }
        catch (TaskCanceledException)
        {
            await DisplayAlertAsync("Eroare",
                "Serverul nu răspunde. Timpul de așteptare a expirat.", "OK");
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync("Eroare",
                "Lista nu a putut fi salvată. Verificați conexiunea.", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare",
                $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");

            if (!confirm)
                return;

            try
            {
                await service.DeleteShopListAsync(slist);
            }
            catch (TaskCanceledException)
            {
                await DisplayAlertAsync("Eroare",
                    "Serverul nu răspunde. Timpul de așteptare a expirat.", "OK");
                return;
            }
            catch (HttpRequestException)
            {
                await DisplayAlertAsync("Eroare",
                    "Lista nu a putut fi ștearsă. Verificați conexiunea.", "OK");
                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
}