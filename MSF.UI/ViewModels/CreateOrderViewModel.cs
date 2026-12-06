using MSF.Models;
using MSF.Services;
using MSF.Repositories;

namespace MSF.UI.ViewModels
{
	public class CreateOrderViewModel
	{
		private IOrderService orderService;
		private IProductRepository productRepository;

		public Order CurrentOrder { get; set; }
		public Product SelectedProduct { get; set; }

		public void CreateOrder()
		{
			CurrentOrder = new Order
			{
				OrderDate = DateTime.Now,
				TotalPrice = 0,
			};
			orderService.SaveOrder(CurrentOrder);
        }
		public void AddProduct()
		{
		}
		public void RemoveProduct()
		{
		}
		public void SaveOrder()
		{
		}
		public void UpdateOrder()
		{
		}
		public void DeleteOrder()
		{
		}
		public decimal CalculatePrice()
		{
			return 0;
		}
	}
}