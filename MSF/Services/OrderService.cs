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
            // Gemmer først ordren og får dens OrderId.
            orderRepository.Save(order);

            // Gennemgår alle produkter i ordren.
            foreach (OrderLine orderLine in order.OrderLines)
            {
                // Gemmer ordrelinjen med det tilhørende OrderId.
                orderRepository.AddOrderLine(order.OrderId, orderLine);
            }
        }

        public void UpdateOrder(Order order)
		{
			orderRepository.Update(order);
		}

        // UC03: Annullerer en ordre, hvis dens status tillader det.
        public bool CancelOrder(int orderId)
        {
            // Kontrollerer, at ordrenummeret er gyldigt.
            if (orderId <= 0)
                return false;

            // Henter den eksisterende ordre.
            Order? order = orderRepository.GetById(orderId);

            // Kontrollerer, at ordren findes.
            if (order == null)
                return false;

            // Afsluttede og annullerede ordrer må ikke annulleres igen.
            if (order.Status == "Completed" ||
                order.Status == "Cancelled")
                return false;

            // Annullerer ordren via repository-laget.
            orderRepository.CancelOrder(orderId);

            // Returnerer true, når annulleringen er gennemført.
            return true;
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