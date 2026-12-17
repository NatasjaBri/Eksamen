using System;
using System.Collections.Generic;
using System.Text;
using MSF.Models;
using MSF.Services;
using System.ComponentModel;

namespace MSF.UI.ViewModels
{
    public class SearchOrderViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        // Modtager den eksisterende OrderService.
        private readonly IOrderService orderService;

        // Ordrenummeret medarbejderen indtaster i søgefeltet.
        public string SearchOrderId { get; set; } = string.Empty;

        // Den fundne ordre.
        private Order? _foundOrder;

        public Order? FoundOrder
        {
            get => _foundOrder;
            set
            {
                _foundOrder = value;
                OnPropertyChanged(nameof(FoundOrder));
                OnPropertyChanged(nameof(HasFoundOrder));
                OnPropertyChanged(nameof(CanCancelOrder));
            }
        }

        // Fortæller WPF, om der er fundet en ordre.
        public bool HasFoundOrder => FoundOrder != null;

        // Kontrollerer, om den fundne ordre må annulleres.
        public bool CanCancelOrder =>
            FoundOrder != null &&
            FoundOrder.Status != "Completed" &&
            FoundOrder.Status != "Cancelled";


        // Besked til medarbejderen.
        private string _searchMessage = string.Empty;

        public string SearchMessage
        {
            get => _searchMessage;
            set
            {
                _searchMessage = value;
                OnPropertyChanged(nameof(SearchMessage));
            }
        }

        // Modtager den eksisterende OrderService.
        public SearchOrderViewModel(IOrderService orderService)
        {
            this.orderService = orderService;
        }

        // UC04: Søger efter en ordre.
        // UC04: Søger efter en ordre ud fra ordrenummeret.
        // UC04: Søger efter en ordre ud fra ordrenummeret.
        public void SearchOrder()
        {
            // Kontrollerer, om ordrenummeret er gyldigt.
            if (!int.TryParse(SearchOrderId, out int orderId) || orderId <= 0)
            {
                FoundOrder = null;
                SearchMessage = "Indtast et gyldigt ordrenummer.";
                return;
            }

            try
            {
                // Henter ordren gennem service-laget.
                FoundOrder = orderService.GetOrderById(orderId);

                if (FoundOrder == null)
                {
                    SearchMessage = "Ordren blev ikke fundet.";
                    return;
                }

                SearchMessage = "Ordren blev fundet.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number == 50030)
            {
                // SQL Server melder, at ordren ikke findes.
                FoundOrder = null;
                SearchMessage = "Ordren blev ikke fundet.";
            }
        }

        // UC03: Annullerer den fundne ordre via service-laget.
        public bool CancelOrder()
        {
            // Kontrollerer, at der er fundet en ordre, som må annulleres.
            if (!CanCancelOrder || FoundOrder == null)
                return false;

            // Forsøger at annullere ordren gennem OrderService.
            bool success = orderService.CancelOrder(FoundOrder.OrderId);

            // Opdaterer kun visningen, hvis annulleringen lykkedes.
            if (success)
            {
                // Opdaterer status på den fundne ordre.
                FoundOrder.Status = "Cancelled";

                // Giver WPF besked om, at ordreoplysningerne er ændret.
                OnPropertyChanged(nameof(FoundOrder));

                // Deaktiverer annulleringsknappen.
                OnPropertyChanged(nameof(CanCancelOrder));

                // Viser en besked til medarbejderen.
                SearchMessage = "Ordren er annulleret.";
            }
            else
            {
                SearchMessage = "Ordren kunne ikke annulleres.";
            }

            return success;
        }
        // Viser en fejlbesked til medarbejderen.
        public void ShowError(string message)
        {
            SearchMessage = message;
        }
    }
}