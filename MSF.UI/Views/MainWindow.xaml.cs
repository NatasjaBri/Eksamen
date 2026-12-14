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

namespace MSF.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Opretter de eksisterende klasser til ordrebehandling.
            var databaseConnection = new MSF.Data.DatabaseConnection();
            var orderRepository = new MSF.Repositories.OrderRepository(databaseConnection);
            var productRepository = new MSF.Repositories.ProductRepository(databaseConnection);
            var orderService = new MSF.Services.OrderService(orderRepository);

            // Opretter ViewModel og forbinder den med ordrevisningen.
            var viewModel = new MSF.UI.ViewModels.CreateOrderViewModel(
                orderService,
                productRepository);

            // Viser ordreformularen i hovedvinduet.
            MainContent.Content = new MSF.UI.Views.CreateOrderView(viewModel);
        }
    }
}