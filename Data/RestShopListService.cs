using System.Net;
using System.Net.Http.Json;
using MedreaDianaLab7.Models;

namespace MedreaDianaLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    // GET - afișarea listelor
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>(
            "api/shoplists") ?? [];
    }

    // Sarcina 1 - Căutarea listelor pe server
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        return await client.GetFromJsonAsync<List<ShopList>>(
            $"api/shoplists/search?text={Uri.EscapeDataString(text)}")
            ?? [];
    }

    // POST - adăugare, PUT - modificare
    public async Task SaveShopListAsync(ShopList slist)
    {
        using HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync(
                $"api/shoplists/{slist.ID}", slist);

        // Sarcina 2 - Verificarea descrierilor unice
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new HttpRequestException(
                "Există deja o listă cu această descriere.",
                null,
                HttpStatusCode.Conflict);
        }

        response.EnsureSuccessStatusCode();
    }

    // DELETE - ștergerea unei liste
    public async Task DeleteShopListAsync(ShopList slist)
    {
        using HttpResponseMessage response =
            await client.DeleteAsync($"api/shoplists/{slist.ID}");

        response.EnsureSuccessStatusCode();
    }
}