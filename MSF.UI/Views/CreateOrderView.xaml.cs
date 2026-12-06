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
using MSF.UI.ViewModels;

namespace MSF.UI.Views
{
    /// <summary>
    /// Interaction logic for CreateOrderView.xaml
    /// </summary>
    public partial class CreateOrderView : UserControl
    {
        private readonly CreateOrderViewModel _viewModel;

        public CreateOrderView(CreateOrderViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
        }

        private void CreateOrder_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.CreateOrder();
        }
    }
}

