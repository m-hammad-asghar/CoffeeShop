using CoffeeShopAppLab12;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CoffeeShopAppLab12
{
    public class CoffeeShop
    {
        private int stock;
        private int nextOrderId;
        private readonly decimal pricePerCup;
        private readonly List<PreOrder> preOrders;

        public CoffeeShop(int initialStock, decimal pricePerCup)
        {
            if (initialStock < 0)
                throw new ArgumentException("Initial stock cannot be negative.");
            if (pricePerCup <= 0)
                throw new ArgumentException("Price must be greater than zero.");

            stock = initialStock;
            this.pricePerCup = pricePerCup;
            nextOrderId = 1;
            preOrders = new List<PreOrder>();
        }

        public int AddCoffee(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            stock += quantity;
            return stock;
        }

        public int SubtractCoffee(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");
            if (quantity > stock)
                throw new InvalidOperationException("Not enough coffee in stock.");

            stock -= quantity;
            return stock;
        }

        public int RemainingCoffee()
        {
            return stock;
        }

        public PreOrder PreOrderBooking(string customerName, int quantity)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("Customer name is required.");

            SubtractCoffee(quantity);

            PreOrder order = new PreOrder(nextOrderId++, customerName.Trim(), quantity);
            preOrders.Add(order);
            return order;
        }

        public Invoice GenerateInvoice(int orderId)
        {
            PreOrder order = preOrders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                throw new KeyNotFoundException("No pre-order found with ID " + orderId + ".");

            return new Invoice(order, pricePerCup);
        }
    }
}