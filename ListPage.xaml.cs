using SQLite;
using MedreaDianaLab7.Data;
using MedreaDianaLab7.Models;

namespace MedreaDianaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    private async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introduceți descrierea listei de cumpărături.",
                "OK");
            return;
        }

        if (!decimal.TryParse(budgetEntry.Text,
                      System.Globalization.NumberStyles.AllowDecimalPoint |
                      System.Globalization.NumberStyles.AllowLeadingSign,
                      System.Globalization.CultureInfo.CurrentCulture,
                      out decimal budget) || budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Introdu un buget mai mare decât zero.",
                "OK");
            return;
        }

        slist.Budget = budget;
        slist.Date = DateTime.Now;

        try
        {
            await database.SaveShopListAsync(slist);
        }
        catch (SQLiteException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Există deja o listă cu această descriere.",
                "OK");
            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                $"Ștergeți lista „{slist.Description}”?",
                "Da",
                "Nu");

            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }

        await Shell.Current.GoToAsync("..");
    }
}