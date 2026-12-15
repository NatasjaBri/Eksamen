using MSF.Models;
using MSF.UI.ViewModels;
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
using System.Windows.Shapes;

namespace MSF.UI.Views
{
    public partial class CreateOrderView : UserControl
    {
        private readonly CreateOrderViewModel _viewModel;

        public CreateOrderView(CreateOrderViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;
        }

        // UC01: Opretter en ny ordre.
        private void CreateOrder_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.CreateOrder();
        }

        // UC02: Tilføjer et produkt til ordren.
        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AddProduct();
        }

        // UC02: Fjerner den valgte ordrelinje.
        private void RemoveProduct_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.RemoveProduct();
        }

        // UC01: Gemmer ordren via servicelaget.
        private void SaveOrder_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.SaveOrder();
        }

        // UC02: Registrerer kundens proteinvalg.
        private void ProteinComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox &&
                comboBox.SelectedItem is ProteinType protein)
            {
                _viewModel.SelectProtein(protein.ProteinChoiceId);
            }
        }

        // UC02: Registrerer kundens valg af smørelse.
        private void SpreadComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox &&
                comboBox.SelectedItem is SpreadType spread)
            {
                _viewModel.SelectSpread(spread.SpreadChoiceId);
            }
        }

        // UC02: Registrerer en ingrediens, kunden ikke ønsker.
        private void Ingredient_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox &&
                checkBox.DataContext is Ingredient ingredient)
            {
                _viewModel.RemoveIngredient(ingredient.IngredientId);
            }
        }

        // UC02: Fortryder fravalg af en ingrediens.
        private void Ingredient_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox &&
                checkBox.DataContext is Ingredient ingredient &&
                _viewModel.SelectedOrderLine != null)
            {
                _viewModel.SelectedOrderLine.RemovedIngredientIds
                    .Remove(ingredient.IngredientId);
            }
        }
    }
}