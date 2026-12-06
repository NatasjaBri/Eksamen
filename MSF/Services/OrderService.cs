using System;
using System.Collections.Generic;
using System.Text;
using MSF.Models;
using MSF.Repositories;

namespace MSF.Services
{
	public class OrderService : IOrderService
    {
		private readonly IOrderRepository orderRepository;

		public OrderService(IOrderRepository orderRepository)
		{
			this.orderRepository = orderRepository;
		}

		public void SaveOrder(Order order)
		{
			orderRepository.Save(order);
		}

		public void UpdateOrder(Order order)
		{
			orderRepository.Update(order);
		}

		public void DeleteOrder(int orderId)
		{
			orderRepository.Delete(orderId);
		}

		public Order GetOrderById(int orderId)
		{
			return orderRepository.GetById(orderId);
		}

		public decimal CalculateTotalPrice(Order order)
		{
			return order.OrderLines.Sum(line => line.LinePrice * line.Quantity);
        }
	}
}