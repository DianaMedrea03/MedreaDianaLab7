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
		return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists")
			?? [];
	}

	// POST - adăugare, PUT - modificare
	public async Task SaveShopListAsync(ShopList slist)
	{
		HttpResponseMessage response = slist.ID == 0
			? await client.PostAsJsonAsync("api/shoplists", slist)
			: await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

		response.EnsureSuccessStatusCode();
	}

	// DELETE - ștergerea unei liste
	public async Task DeleteShopListAsync(ShopList slist)
	{
		HttpResponseMessage response =
			await client.DeleteAsync($"api/shoplists/{slist.ID}");

		response.EnsureSuccessStatusCode();
	}
}