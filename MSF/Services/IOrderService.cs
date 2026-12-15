using System;
using System.Collections.Generic;
using System.Text;
using MSF.Models;

namespace MSF.Services
{
	public interface IOrderService
	{
		void SaveOrder(Order order);

		void UpdateOrder(Order order);

        // UC03: Annullerer en ordre og returnerer, om annulleringen lykkedes.
        bool CancelOrder(int orderId);

        Order GetOrderById(int orderId);

		decimal CalculateTotalPrice(Order order);
	}
}