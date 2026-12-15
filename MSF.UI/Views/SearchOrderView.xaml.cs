using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MSF.UI.ViewModels;

namespace MSF.UI.Views
{
    public partial class SearchOrderView : UserControl
    {
        private readonly SearchOrderViewModel viewModel;

        public SearchOrderView(SearchOrderViewModel viewModel)
        {
            InitializeComponent();

            this.viewModel = viewModel;
            DataContext = viewModel;
        }

        private void SearchOrder_Click(object sender, RoutedEventArgs e)
        {
            viewModel.SearchOrder();
        }

        // UC03: Beder medarbejderen bekræfte annulleringen.
        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            // Kontrollerer, at der er fundet en ordre, som må annulleres.
            if (!viewModel.CanCancelOrder || viewModel.FoundOrder == null)
                return;

            // Viser en bekræftelsesboks med ordrenummeret.
            MessageBoxResult result = MessageBox.Show(
                $"Er du sikker på, at du vil annullere ordre {viewModel.FoundOrder.OrderId}?",
                "Bekræft annullering",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            // Afslutter, hvis medarbejderen vælger Nej.
            if (result != MessageBoxResult.Yes)
                return;

            // Forsøger at annullere ordren gennem ViewModel.
            try
            {
                viewModel.CancelOrder();
            }
            catch (Exception)
            {
                // Viser fejlbeskeden i søgevisningen.
                viewModel.ShowError(
                    "Der opstod en fejl under annulleringen. Ordren er ikke annulleret.");

                // Viser også en fejlbesked i en dialogboks.
                MessageBox.Show(
                    "Der opstod en fejl under annulleringen. Ordren er ikke annulleret.",
                    "Fejl ved annullering",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}