using System;
using System.Collections.Generic;
using System.IO;

namespace OnlineStoreApp
{
    public class FileHandler
    {
        private string filePath;

        public FileHandler(string path)
        {
            filePath = path;
        }

        public List<Product> LoadProducts()
        {
            List<Product> loadedProducts = new List<Product>();

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл бази даних не знайдено. Буде створено новий.");
                return loadedProducts;
            }

            string[] lines = File.ReadAllLines(filePath);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');
                if (parts.Length == 6)
                {
                    int id = int.Parse(parts[0]);
                    string name = parts[1];
                    string category = parts[2];
                    double price = double.Parse(parts[3]);
                    string size = parts[4];
                    int stock = int.Parse(parts[5]);

                    loadedProducts.Add(new Product(id, name, category, price, size, stock));
                }
            }
            return loadedProducts;
        }

        public void SaveProducts(List<Product> catalog)
        {
            List<string> lines = new List<string>();
            for (int i = 0; i < catalog.Count; i++)
            {
                lines.Add(catalog[i].ToCsvString());
            }
            File.WriteAllLines(filePath, lines);
        }
    }
}