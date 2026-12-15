using MSF.Models;
using MSF.Services;
using MSF.Repositories;
using System;
using System.Linq;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace MSF.UI.ViewModels
{
    public class CreateOrderViewModel : INotifyPropertyChanged
    {
        // Giver WPF besked, når noget ændres.
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        private readonly IOrderService orderService;
        private readonly IProductRepository productRepository;

        // Den aktuelle ordre.
        private Order? _currentOrder;

        public Order? CurrentOrder
        {
            get => _currentOrder;
            set
            {
                _currentOrder = value;
                OnPropertyChanged(nameof(CurrentOrder));
                OnPropertyChanged(nameof(VisibleOrderLines));
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        // Produktet, medarbejderen vælger.
        private Product? _selectedProduct;

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged(nameof(SelectedProduct));
            }
        }

        // Ordrelinjen, som medarbejderen tilpasser.
        private OrderLine? _selectedOrderLine;

        public OrderLine? SelectedOrderLine
        {
            get => _selectedOrderLine;
            set
            {
                _selectedOrderLine = value;
                OnPropertyChanged(nameof(SelectedOrderLine));
            }
        }

        // Produkterne fra databasen.
        public ObservableCollection<Product> Products { get; }
            = new();

        // Valgmuligheder for det valgte produkt.
        public ObservableCollection<ProteinType> AvailableProteins { get; }
            = new();

        public ObservableCollection<SpreadType> AvailableSpreads { get; }
            = new();

        public ObservableCollection<Ingredient> AvailableIngredients { get; }
            = new();

        // Viser ordrelinjerne i WPF.
        public OrderLine[] VisibleOrderLines =>
            CurrentOrder?.OrderLines.ToArray() ?? Array.Empty<OrderLine>();

        // Viser den aktuelle totalpris.
        public decimal TotalPrice =>
            CurrentOrder?.TotalPrice ?? 0;

        // Modtager eksisterende service og repository.
        public CreateOrderViewModel(
            IOrderService orderService,
            IProductRepository productRepository)
        {
            this.orderService = orderService;
            this.productRepository = productRepository;

            // Henter produkterne fra SQL.
            foreach (Product product in productRepository.GetAllProducts())
            {
                Products.Add(product);
            }
        }

        // UC01: Opretter en ny ordre.
        public void CreateOrder()
        {
            CurrentOrder = new Order
            {
                EmployeeId = 1, // Midlertidigt til test.
                OrderDate = DateTime.Now,
                TotalPrice = 0,
                Status = "Created"
            };

            SelectedOrderLine = null;
        }

        // UC02: Tilføjer det valgte produkt.
        public void AddProduct()
        {
            if (CurrentOrder == null || SelectedProduct == null)
                return;

            OrderLine orderLine = new OrderLine
            {
                ProductId = SelectedProduct.ProductId,
                Quantity = 1,
                UnitPrice = SelectedProduct.Price,
                LinePrice = SelectedProduct.Price
            };

            CurrentOrder.OrderLines.Add(orderLine);

            SelectedOrderLine = orderLine;

            UpdateOrderDisplay();
        }

        // UC02: Fjerner den valgte ordrelinje.
        public void RemoveProduct()
        {
            if (CurrentOrder == null || SelectedOrderLine == null)
                return;

            CurrentOrder.OrderLines.Remove(SelectedOrderLine);

            SelectedOrderLine = null;

            UpdateOrderDisplay();
        }

        // UC02: Gemmer proteinvalget.
        public void SelectProtein(int proteinChoiceId)
        {
            if (SelectedOrderLine == null)
                return;

            SelectedOrderLine.ProteinChoiceId = proteinChoiceId;
        }

        // UC02: Gemmer smørelsesvalget.
        public void SelectSpread(int spreadChoiceId)
        {
            if (SelectedOrderLine == null)
                return;

            SelectedOrderLine.SpreadChoiceId = spreadChoiceId;
        }

        // UC02: Registrerer et ingrediensfravalg.
        public void RemoveIngredient(int ingredientId)
        {
            if (SelectedOrderLine == null)
                return;

            SelectedOrderLine.RemoveIngredient(ingredientId);
        }

        // UC02: Fortryder et ingrediensfravalg.
        public void UndoRemoveIngredient(int ingredientId)
        {
            if (SelectedOrderLine == null)
                return;

            SelectedOrderLine.RemovedIngredientIds.Remove(ingredientId);
        }

        // Opdaterer ordreoversigten og totalprisen.
        private void UpdateOrderDisplay()
        {
            if (CurrentOrder == null)
                return;

            CurrentOrder.TotalPrice = CalculatePrice();

            OnPropertyChanged(nameof(VisibleOrderLines));
            OnPropertyChanged(nameof(TotalPrice));
        }

        // Beregner ordrens samlede pris.
        public decimal CalculatePrice()
        {
            if (CurrentOrder == null)
                return 0;

            return CurrentOrder.OrderLines.Sum(
                line => line.Quantity * line.UnitPrice);
        }

        // UC01: Gemmer ordren via servicelaget.
        public void SaveOrder()
        {
            if (CurrentOrder == null)
                return;

            if (CurrentOrder.OrderLines.Count == 0)
                return;

            if (CurrentOrder.EmployeeId <= 0)
                return;

            CurrentOrder.TotalPrice = CalculatePrice();

            orderService.SaveOrder(CurrentOrder);

            OnPropertyChanged(nameof(CurrentOrder));
            OnPropertyChanged(nameof(TotalPrice));
        }

        // Opdaterer en eksisterende ordre.
        public void UpdateOrder()
        {
            if (CurrentOrder == null || CurrentOrder.OrderId <= 0)
                return;

            CurrentOrder.TotalPrice = CalculatePrice();

            orderService.UpdateOrder(CurrentOrder);

            OnPropertyChanged(nameof(TotalPrice));
        }

        // Modtager produktets valgmuligheder fra repositorylaget.
        // Bruges, når Martin har leveret metoderne.
        public void SetProductOptions(
            IEnumerable<ProteinType> proteins,
            IEnumerable<SpreadType> spreads,
            IEnumerable<Ingredient> ingredients)
        {
            AvailableProteins.Clear();
            AvailableSpreads.Clear();
            AvailableIngredients.Clear();

            foreach (ProteinType protein in proteins)
                AvailableProteins.Add(protein);

            foreach (SpreadType spread in spreads)
                AvailableSpreads.Add(spread);

            foreach (Ingredient ingredient in ingredients)
                AvailableIngredients.Add(ingredient);
        }
    }
}