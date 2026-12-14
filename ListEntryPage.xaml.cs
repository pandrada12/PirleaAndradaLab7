using PirleaAndradaLab7.Data;
using PirleaAndradaLab7.Models;

namespace PirleaAndradaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService _shopListService;
    List<ShopList> _allShopLists = [];

    public ListEntryPage(IShopListService shopListService)
    {
        InitializeComponent();
        _shopListService = shopListService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            _allShopLists = await _shopListService.GetShopListsAsync();
            collectionView.ItemsSource = _allShopLists;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    async void OnShopListAddedClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListPage(_shopListService)
        {
            BindingContext = new ShopList()
        });
    }

    async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is ShopList selected)
        {
            ((CollectionView)sender).SelectedItem = null;
            await Navigation.PushAsync(new ListPage(_shopListService)
            {
                BindingContext = selected
            });
        }
    }

    void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(searchText))
        {
            collectionView.ItemsSource = _allShopLists;
        }
        else
        {
            collectionView.ItemsSource = _allShopLists
                .Where(s => s.Description != null &&
                            s.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
