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
        // Opretter en instans af IOrderService, som bruges til at håndtere ordrelogik.
        private readonly MSF.Services.IOrderService orderService;
        public MainWindow()
        {
            InitializeComponent();

            // Opretter de eksisterende klasser til ordrebehandling.
            var databaseConnection = new MSF.Data.DatabaseConnection();
            var orderRepository = new MSF.Repositories.OrderRepository(databaseConnection);
            var productRepository = new MSF.Repositories.ProductRepository(databaseConnection);
            orderService = new MSF.Services.OrderService(orderRepository);

            // Opretter ViewModel og forbinder den med ordrevisningen.
            var viewModel = new MSF.UI.ViewModels.CreateOrderViewModel(
                orderService,
                productRepository);

            // Viser ordreformularen i hovedvinduet.
            MainContent.Content = new MSF.UI.Views.CreateOrderView(viewModel);
        }
        // UC04: Åbner visningen til søgning efter ordrer.
        private void SearchOrder_Click(object sender, RoutedEventArgs e)
        {
            var viewModel = new MSF.UI.ViewModels.SearchOrderViewModel(orderService);

            MainContent.Content = new MSF.UI.Views.SearchOrderView(viewModel);
        }
    }
}