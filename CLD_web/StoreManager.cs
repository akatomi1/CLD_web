using System;
using System.Collections.Generic;

namespace OnlineStoreApp
{
    public class StoreManager
    {
        private List<Product> catalog;
        private Cart activeCart;
        private FileHandler fileHandler;

        public StoreManager(string dbPath)
        {
            fileHandler = new FileHandler(dbPath);
            catalog = fileHandler.LoadProducts();
            activeCart = new Cart();

            // Якщо база порожня, створюємо стартовий асортимент
            if (catalog.Count == 0)
            {
                catalog.Add(new Product(1, "Худі contre le destin", "Darkwear", 2400.00, "L", 15));
                catalog.Add(new Product(2, "Футболка Opium", "T-Shirts", 1200.00, "M", 30));
                catalog.Add(new Product(3, "Штани карго", "Pants", 1850.00, "M", 10));
                fileHandler.SaveProducts(catalog);
            }
        }

        public void DisplayCatalog()
        {
            Console.WriteLine("\n--- КАТАЛОГ ТОВАРІВ ---");
            for (int i = 0; i < catalog.Count; i++)
            {
                catalog[i].DisplayInfo();
            }
        }

        public Product FindProductById(int id)
        {
            for (int i = 0; i < catalog.Count; i++)
            {
                if (catalog[i].Id == id)
                {
                    return catalog[i];
                }
            }
            return null;
        }

        public void ProcessAddToCart()
        {
            Console.Write("Введіть ID товару для додавання в кошик: ");
            if (int.TryParse(Console.ReadLine(), out int inputId))
            {
                Product found = FindProductById(inputId);
                if (found != null && found.Stock > 0)
                {
                    activeCart.AddProduct(found);
                }
                else if (found != null && found.Stock <= 0)
                {
                    Console.WriteLine("На жаль, цього товару немає в наявності.");
                }
                else
                {
                    Console.WriteLine("Товар з таким ID не знайдено.");
                }
            }
            else
            {
                Console.WriteLine("Некоректний ввід. Введіть число.");
            }
        }

        public void ProcessCheckout()
        {
            if (activeCart.Items.Count == 0)
            {
                Console.WriteLine("Неможливо оформити замовлення. Кошик порожній.");
                return;
            }

            Console.WriteLine("\n--- ОФОРМЛЕННЯ ЗАМОВЛЕННЯ ---");
            double total = activeCart.CalculateTotal();

            for (int i = 0; i < activeCart.Items.Count; i++)
            {
                Product cartItem = activeCart.Items[i];
                Product catalogItem = FindProductById(cartItem.Id);

                if (catalogItem != null)
                {
                    catalogItem.Stock -= 1;
                }
            }

            fileHandler.SaveProducts(catalog);
            activeCart.ClearCart();

            Console.WriteLine($"Замовлення успішно оформлено! До сплати: {total} UAH. Дякуємо за покупку.");
        }

        public void StartMenuLoop()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n=== МЕНЮ МАГАЗИНУ ===");
                Console.WriteLine("1. Переглянути каталог");
                Console.WriteLine("2. Додати товар у кошик (за ID)");
                Console.WriteLine("3. Переглянути кошик");
                Console.WriteLine("4. Оформити замовлення");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": DisplayCatalog(); break;
                    case "2": ProcessAddToCart(); break;
                    case "3": activeCart.ShowCart(); break;
                    case "4": ProcessCheckout(); break;
                    case "0": isRunning = false; break;
                    default: Console.WriteLine("Невідома команда. Спробуйте ще раз."); break;
                }
            }
        }
    }
}