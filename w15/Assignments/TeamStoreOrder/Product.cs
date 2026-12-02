namespace TeamStoreOrder
{
    /// <summary>
    /// An item sold in the Fox Valley FC team store.
    /// </summary>
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool HasSizes { get; set; }

        public Product(string name, decimal price, bool hasSizes)
        {
            Name = name;
            Price = price;
            HasSizes = hasSizes;
        }

        // The ComboBox calls ToString() to decide what text to show.
        public override string ToString()
        {
            return Name;
        }
    }
}
