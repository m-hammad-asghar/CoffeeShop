namespace CoffeeShopAppLab12
{
    public class PreOrder
    {
        public int Id { get; private set; }
        public string CustomerName { get; private set; }
        public int Quantity { get; private set; }

        public PreOrder(int id, string customerName, int quantity)
        {
            Id = id;
            CustomerName = customerName;
            Quantity = quantity;
        }
    }
}