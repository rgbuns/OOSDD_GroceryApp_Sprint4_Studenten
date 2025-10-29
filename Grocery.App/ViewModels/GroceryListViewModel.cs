using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Grocery.App.ViewModels
{
    public partial class GroceryListViewModel : BaseViewModel
    {

        public ObservableCollection<GroceryList> GroceryLists { get; set; }

        private readonly IGroceryListService _groceryListService;
        private readonly IClientService _clientService;

        [ObservableProperty]
        private Client client;

        public GroceryListViewModel(
            IGroceryListService groceryListService,
            IClientService clientService)
        {
            Title = "Boodschappenlijst";
            _groceryListService = groceryListService;
            _clientService = clientService;

            Client = _clientService.GetCurrentClient();

            GroceryLists = new(_groceryListService.GetAll());
        }

        [RelayCommand]
        public async Task SelectGroceryList(GroceryList groceryList)
        {
            Dictionary<string, object> parameter = new()
            {
                { nameof(GroceryList), groceryList }
            };

            await Shell.Current.GoToAsync(
                $"{nameof(Views.GroceryListItemsView)}?Titel={groceryList.Name}",
                true,
                parameter);
        }

        [RelayCommand]
        public async Task ShowBoughtProducts()
        {

            if (Client == null)
                return;

            if (Client.Role == Role.Admin)
            {
                await Shell.Current.GoToAsync(nameof(Views.BoughtProductsView));
            }

        }

        public override void OnAppearing()
        {
            base.OnAppearing();
            GroceryLists = new(_groceryListService.GetAll());
        }

        public override void OnDisappearing()
        {
            base.OnDisappearing();
            GroceryLists.Clear();
        }
    }
}
