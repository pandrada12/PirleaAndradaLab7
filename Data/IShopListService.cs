using PirleaAndradaLab7.Models;

namespace PirleaAndradaLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task SaveShopListAsync(ShopList slist);
    Task DeleteShopListAsync(ShopList slist);
    Task<List<ShopList>> SearchShopListsAsync(string text);

}
