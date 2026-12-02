namespace TeamStoreOrder
{
    /// <summary>
    /// One line in the shopping cart: a product, a size, and a quantity.
    /// </summary>
    public class CartItem
    {
        public Product Product { get; set; }
        public string Size { get; set; }
        public int Quantity { get; set; }

        // Read-only (calculated) property
        public decimal LineTotal
        {
            get { return Product.Price * Quantity; }
        }

        public CartItem(Product product, string size, int quantity)
        {
            Product = product;
            Size = size;
            Quantity = quantity;
        }

        public string Description
        {
            get
            {
                if (Size == "")
                {
                    return Product.Name;
                }
                return $"{Product.Name} ({Size})";
            }
        }

        // The ListBox calls ToString() to decide what text to show.
        public override string ToString()
        {
            return $"{Quantity} x {Description}  -  {LineTotal:C}";
        }
    }
}
