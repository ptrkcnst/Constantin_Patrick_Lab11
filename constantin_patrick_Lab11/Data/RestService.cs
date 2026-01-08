using System.Text;
using Newtonsoft.Json;
using constantin_patrick_Lab11.Models;

namespace constantin_patrick_Lab11.Data;

public class RestService : IRestService
{
    readonly HttpClient client;
    readonly string RestUrl = "https://192.169.0.8:45455/api/shoplists/0";
    public List<ShopList> Items { get; private set; } = new();

    public RestService()
    {
        var httpClientHandler = new HttpClientHandler();
        httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
        client = new HttpClient(httpClientHandler);
    }

    public async Task<List<ShopList>> RefreshDataAsync()
    {
        Items = new List<ShopList>();
        var uri = new Uri(string.Format(RestUrl, string.Empty));
        var response = await client.GetAsync(uri);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<ShopList>>(content);
            Items = result ?? new List<ShopList>();
        }
        return Items;
    }

    public async Task SaveShopListAsync(ShopList item, bool isNewItem = true)
    {
        var uri = new Uri(string.Format(RestUrl, string.Empty));
        var json = JsonConvert.SerializeObject(item);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        if (isNewItem)
        {
            await client.PostAsync(uri, content);
        }
        else
        {
            await client.PutAsync(uri, content);
        }
    }

    public async Task DeleteShopListAsync(int id)
    {
        var uri = new Uri(string.Format(RestUrl, id));
        await client.DeleteAsync(uri);
    }
}
