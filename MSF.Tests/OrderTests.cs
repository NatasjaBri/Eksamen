using System;
using System.Collections.Generic;
using System.Text;

namespace MSF.Tests
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void Order_Should_Be_Created()
        {
            // Arrange
            var order = new MSF.Models.Order();

            // Assert
            Assert.IsNotNull(order);
        }
    }
}
