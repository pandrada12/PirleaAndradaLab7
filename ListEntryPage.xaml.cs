using PirleaAndradaLab7.Data;
using PirleaAndradaLab7.Models;

namespace PirleaAndradaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService _shopListService;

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
            collectionView.ItemsSource = await _shopListService.GetShopListsAsync();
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

    async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            var searchText = e.NewTextValue?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(searchText))
            {
                collectionView.ItemsSource = await _shopListService.GetShopListsAsync();
            }
            else
            {
                collectionView.ItemsSource = await _shopListService.SearchShopListsAsync(searchText);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    async void OnRefreshing(object sender, EventArgs e)
    {
        try
        {
            collectionView.ItemsSource = await _shopListService.GetShopListsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }
}
