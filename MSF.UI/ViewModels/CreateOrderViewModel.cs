using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using MSF.Models;
using MSF.Repositories;
using MSF.Services;

namespace MSF.UI.ViewModels
{
    public class CreateOrderViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        private readonly IOrderService orderService;
        private readonly IProductRepository productRepository;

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

        private Product? _selectedProduct;

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;

                SetProductOptions(
                    _selectedProduct?.ProteinTypes.AsEnumerable()
                        ?? Enumerable.Empty<ProteinType>(),
                    _selectedProduct?.SpreadTypes.AsEnumerable()
                        ?? Enumerable.Empty<SpreadType>(),
                    _selectedProduct?.Ingredients.AsEnumerable()
                        ?? Enumerable.Empty<Ingredient>());

                OnPropertyChanged(nameof(SelectedProduct));
            }
        }

        private OrderLine? _selectedOrderLine;

        public OrderLine? SelectedOrderLine
        {
            get => _selectedOrderLine;
            set
            {
                if (_selectedOrderLine == value)
                    return;

                _selectedOrderLine = value;

                Product? product = Products.FirstOrDefault(
                    p => p.ProductId == value?.ProductId);

                SetProductOptions(
                    product?.ProteinTypes.AsEnumerable()
                        ?? Enumerable.Empty<ProteinType>(),
                    product?.SpreadTypes.AsEnumerable()
                        ?? Enumerable.Empty<SpreadType>(),
                    product?.Ingredients.AsEnumerable()
                        ?? Enumerable.Empty<Ingredient>());

                OnPropertyChanged(nameof(SelectedOrderLine));
            }
        }

        public ObservableCollection<Product> Products { get; } = new();

        public ObservableCollection<ProteinType> AvailableProteins { get; } = new();

        public ObservableCollection<SpreadType> AvailableSpreads { get; } = new();

        public ObservableCollection<Ingredient> AvailableIngredients { get; } = new();

        public OrderLine[] VisibleOrderLines =>
            CurrentOrder?.OrderLines.ToArray() ?? Array.Empty<OrderLine>();

        public decimal TotalPrice =>
            CurrentOrder?.TotalPrice ?? 0;

        public CreateOrderViewModel(
            IOrderService orderService,
            IProductRepository productRepository)
        {
            this.orderService = orderService;
            this.productRepository = productRepository;

            foreach (Product product in this.productRepository.GetAllProducts())
            {
                Products.Add(product);
            }
        }

        // UC01: Opretter en ny ordre i hukommelsen.
        public void CreateOrder()
        {
            CurrentOrder = new Order
            {
                EmployeeId = 1,
                OrderDate = DateTime.Now,
                TotalPrice = 0,
                Status = "Created"
            };

            SelectedOrderLine = null;
        }

        // UC02: Tilføjer produktet og vælger den nye ordrelinje.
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

            UpdateOrderDisplay();
            SelectedOrderLine = orderLine;
        }

        public void RemoveProduct()
        {
            if (CurrentOrder == null || SelectedOrderLine == null)
                return;

            CurrentOrder.OrderLines.Remove(SelectedOrderLine);
            SelectedOrderLine = null;
            UpdateOrderDisplay();
        }

        public void SelectProtein(int proteinChoiceId)
        {
            if (SelectedOrderLine == null)
                return;

            SelectedOrderLine.ProteinChoiceId = proteinChoiceId;
        }

        public void SelectSpread(int spreadChoiceId)
        {
            if (SelectedOrderLine == null)
                return;

            SelectedOrderLine.SpreadChoiceId = spreadChoiceId;
        }

        public void RemoveIngredient(int ingredientId)
        {
            if (SelectedOrderLine == null)
                return;

            SelectedOrderLine.RemoveIngredient(ingredientId);
        }

        public void UndoRemoveIngredient(int ingredientId)
        {
            if (SelectedOrderLine == null)
                return;

            SelectedOrderLine.RemovedIngredientIds.Remove(ingredientId);
        }

        private void UpdateOrderDisplay()
        {
            if (CurrentOrder == null)
                return;

            CurrentOrder.TotalPrice = CalculatePrice();

            OnPropertyChanged(nameof(VisibleOrderLines));
            OnPropertyChanged(nameof(TotalPrice));
        }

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

        public void UpdateOrder()
        {
            if (CurrentOrder == null || CurrentOrder.OrderId <= 0)
                return;

            CurrentOrder.TotalPrice = CalculatePrice();

            orderService.UpdateOrder(CurrentOrder);

            OnPropertyChanged(nameof(TotalPrice));
        }

        // Opdaterer de valgmuligheder, som WPF viser.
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
