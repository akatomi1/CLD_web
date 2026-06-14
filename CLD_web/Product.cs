namespace OnlineStoreApp
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public string Size { get; set; }
        public int Stock { get; set; }

        public Product(int id, string name, string category, double price, string size, int stock)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
            Size = size;
            Stock = stock;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"[{Id}] {Name} | {Category} | Size: {Size} | {Price} UAH | In Stock: {Stock}");
        }

        public string ToCsvString()
        {
            return $"{Id};{Name};{Category};{Price};{Size};{Stock}";
        }
    }
}