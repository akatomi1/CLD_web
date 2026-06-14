using System;

namespace OnlineStoreApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Налаштовуємо консоль для правильного відображення української мови
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Ініціалізація системи...");

            // Створюємо магазин та передаємо назву файлу бази даних
            StoreManager store = new StoreManager("inventory.csv");

            // Запускаємо головне меню
            store.StartMenuLoop();
        }
    }
}