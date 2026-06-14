using System;
using System.Collections.Generic;

namespace OnlineStoreApp
{
    public class Cart
    {
        private List<Product> items = new List<Product>();

        public void AddProduct(Product product)
        {
            items.Add(product);
            Console.WriteLine($"Товар '{product.Name}' успішно додано до кошика!");
        }

        public double CalculateTotal()
        {
            double total = 0;
            for (int i = 0; i < items.Count; i++)
            {
                total += items[i].Price;
            }
            return total;
        }

        public void ShowCart()
        {
            Console.WriteLine("\n--- ВАШ КОШИК ---");
            if (items.Count == 0)
            {
                Console.WriteLine("Кошик порожній.");
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                items[i].DisplayInfo();
            }
            Console.WriteLine($"\nЗагальна сума до сплати: {CalculateTotal()} UAH.");
        }

        public void ClearCart()
        {
            items.Clear();
        }

        public List<Product> Items => items;
    }
}