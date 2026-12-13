using CoffeeShopAppLab12;
using System;

namespace CoffeeShopAppLab12
{
    public class Invoice
    {
        public int OrderId { get; private set; }
        public string CustomerName { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal Total { get { return Quantity * UnitPrice; } }
        public DateTime IssuedOn { get; private set; }

        public Invoice(PreOrder order, decimal unitPrice)
        {
            OrderId = order.Id;
            CustomerName = order.CustomerName;
            Quantity = order.Quantity;
            UnitPrice = unitPrice;
            IssuedOn = DateTime.Now;
        }
        public override string ToString()
        {
            return "========== INVOICE ==========\n" +
                   "Order ID   : " + OrderId + "\n" +
                   "Customer   : " + CustomerName + "\n" +
                   "Date       : " + IssuedOn.ToString("dd-MMM-yyyy HH:mm") + "\n" +
                   "Quantity   : " + Quantity + " cup(s)\n" +
                   "Unit Price : " + UnitPrice.ToString("F2") + "\n" +
                   "Total      : " + Total.ToString("F2") + "\n" +
                   "=============================";
        }
    }
}