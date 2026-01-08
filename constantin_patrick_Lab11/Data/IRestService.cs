using constantin_patrick_Lab11.Models;

namespace constantin_patrick_Lab11.Data;

public interface IRestService
{
    Task<List<ShopList>> RefreshDataAsync();
    Task SaveShopListAsync(ShopList item, bool isNewItem = true);
    Task DeleteShopListAsync(int id);
}
