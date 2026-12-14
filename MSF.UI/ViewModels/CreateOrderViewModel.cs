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
        // Giver WPF besked, når en property ændrer værdi.
        public event PropertyChangedEventHandler? PropertyChanged;

        // Opdaterer brugergrænsefladen ved ændringer.
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
        private readonly IOrderService orderService;
        private readonly IProductRepository productRepository;

        // Gemmer den aktuelle ordre.
        private Order? _currentOrder;

        // Giver WPF besked, når der oprettes eller vælges en ordre.
        public Order? CurrentOrder
        {
            get => _currentOrder;

            set
            {
                if (_currentOrder == value)
                    return;

                _currentOrder = value;
                OnPropertyChanged(nameof(CurrentOrder));
            }
        }
        // Det produkt, medarbejderen har valgt.
        private Product? _selectedProduct;

        public Product? SelectedProduct
        {
            get => _selectedProduct;

            set
            {
                if (_selectedProduct == value)
                    return;

                _selectedProduct = value;
                OnPropertyChanged(nameof(SelectedProduct));
            }
        }
        // Den ordrelinje, medarbejderen har valgt at tilpasse.
        // Produkterne, der vises i ordreformularen.
        public ObservableCollection<Product> Products { get; }
            = new ObservableCollection<Product>();
        public OrderLine? SelectedOrderLine { get; set; }
        // Ordrenummeret, som medarbejderen vil søge efter.
        public int SearchOrderId { get; set; }

        // Besked til medarbejderen efter en søgning.
        public string SearchMessage { get; set; } = string.Empty;

        // Modtager service og repository udefra.
        public CreateOrderViewModel(
            IOrderService orderService,
            IProductRepository productRepository)
        {
            this.orderService = orderService;
            this.productRepository = productRepository;
            // Henter produkterne fra databasen til WPF.
            foreach (Product product in productRepository.GetAllProducts())
            {
                Products.Add(product);
            }
        }

        // UC01: Opretter en ny ordre i hukommelsen.
        public void CreateOrder()
        {
            CurrentOrder = new Order
            {
                EmployeeId = 1, // Midlertidigt medarbejder-ID til test.
                OrderDate = DateTime.Now,
                TotalPrice = 0,
                Status = "Created"
            };
            // Nulstiller den valgte ordrelinje ved oprettelse af en ny ordre.
            SelectedOrderLine = null;
        }


        public void AddProduct()
        {
            // Kontrollerer, at der findes en ordre og et valgt produkt.
            if (CurrentOrder == null || SelectedProduct == null)
                return;

            // Opretter en ny ordrelinje med det valgte produkt.
            OrderLine orderLine = new OrderLine
            {
                ProductId = SelectedProduct.ProductId,
                Quantity = 1,
                UnitPrice = SelectedProduct.Price,
                LinePrice = SelectedProduct.Price
            };

            // Tilføjer ordrelinjen til den aktuelle ordre.
            CurrentOrder.OrderLines.Add(orderLine);

            // Vælger den nye ordrelinje, så den kan tilpasses.
            SelectedOrderLine = orderLine;

            // Opdaterer ordrens samlede pris.
            CurrentOrder.TotalPrice = CalculatePrice();
            CurrentOrder.OrderLines.Add(orderLine);

            SelectedOrderLine = orderLine;

            CurrentOrder.TotalPrice = CalculatePrice();

            // Giver WPF besked om, at ordren er opdateret.
            OnPropertyChanged(nameof(CurrentOrder));
        }

            // UC02: Registrerer kundens proteinvalg på den valgte ordrelinje.
            public void SelectProtein(int proteinChoiceId)
        {
            // Kontrollerer, at medarbejderen har valgt en ordrelinje.
            if (SelectedOrderLine == null)
                return;

            // Gemmer proteinvalget på ordrelinjen.
            SelectedOrderLine.ProteinChoiceId = proteinChoiceId;
        }

        // UC02: Registrerer kundens valg af smørelse på ordrelinjen.
        public void SelectSpread(int spreadChoiceId)
        {
            // Kontrollerer, at en ordrelinje er valgt.
            if (SelectedOrderLine == null)
                return;

            // Gemmer smørelsens ID på den valgte ordrelinje.
            SelectedOrderLine.SpreadChoiceId = spreadChoiceId;
        }

        // UC02: Registrerer en fravalgt ingrediens på den valgte ordrelinje.
        public void RemoveIngredient(int ingredientId)
        {
            // Kontrollerer, at en ordrelinje er valgt.
            if (SelectedOrderLine == null)
                return;

            // Bruger den eksisterende metode i OrderLine.
            SelectedOrderLine.RemoveIngredient(ingredientId);
        }

        // UC02: Fjerner den valgte ordrelinje fra ordren.
        public void RemoveProduct()
        {
            // Kontrollerer, at der findes en ordre og en valgt ordrelinje.
            if (CurrentOrder == null || SelectedOrderLine == null)
                return;

            // Fjerner præcis den ordrelinje, medarbejderen har valgt.
            CurrentOrder.OrderLines.Remove(SelectedOrderLine);

            // Nulstiller valget, da ordrelinjen ikke længere findes i ordren.
            SelectedOrderLine = null;

            // Opdaterer ordrens samlede pris.
            CurrentOrder.TotalPrice = CalculatePrice();
            OnPropertyChanged(nameof(CurrentOrder));
        }

        // UC01: Gemmer ordren og dens ordrelinjer.
        public void SaveOrder()
        {
            // Kontrollerer, at der findes en ordre.
            if (CurrentOrder == null)
                return;

            // Kontrollerer, at ordren indeholder produkter.
            if (CurrentOrder.OrderLines.Count == 0)
                return;

            // Kontrollerer, at medarbejder-ID er angivet.
            if (CurrentOrder.EmployeeId <= 0)
                return;

            // Beregner den samlede pris.
            CurrentOrder.TotalPrice = CalculatePrice();

            // Gemmer ordren via service-laget.
            orderService.SaveOrder(CurrentOrder);
        }
        // Opdaterer en eksisterende ordre.
        public void UpdateOrder()
        {
            if (CurrentOrder == null || CurrentOrder.OrderId <= 0)
                return;

            CurrentOrder.TotalPrice = CalculatePrice();

            orderService.UpdateOrder(CurrentOrder);
        }

        // UC03: Annullerer ordren uden at slette den.
        // UC03: Annullerer en ordre uden at slette den.
        public void CancelOrder()
        {
            // Kontrollerer, at ordren findes og er gemt.
            if (CurrentOrder == null || CurrentOrder.OrderId <= 0)
                return;

            // En annulleret eller afsluttet ordre må ikke annulleres igen.
            if (CurrentOrder.Status == "Cancelled" ||
                CurrentOrder.Status == "Completed")
                return;

            // Sender annulleringen til service-laget.
            orderService.CancelOrder(CurrentOrder.OrderId);

            // Opdaterer status i hukommelsen.
            CurrentOrder.Status = "Cancelled";
        }

        // Beregner den samlede pris for ordrelinjerne.
        public decimal CalculatePrice()
        {
            if (CurrentOrder == null)
                return 0;

            return CurrentOrder.OrderLines.Sum(
                line => line.Quantity * line.UnitPrice);
        }

        // UC04: Søger efter en ordre ud fra ordrenummeret.
        public void SearchOrder()
        {
            // Kontrollerer, at ordrenummeret er gyldigt.
            if (SearchOrderId <= 0)
                return;

            // Henter ordren gennem service-laget.
            CurrentOrder = orderService.GetOrderById(SearchOrderId);

            // Nulstiller den tidligere valgte ordrelinje.
            SelectedOrderLine = null;

            // Kontrollerer, om ordren blev fundet.
            if (CurrentOrder == null)
            {
                SearchMessage = "Ordren blev ikke fundet.";
                return;
            }

            SearchMessage = "Ordren blev fundet.";
        }

    }
}