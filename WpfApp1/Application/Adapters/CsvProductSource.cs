using WpfApp1.Application.FileReaders;
using WpfApp1.Models;

namespace WpfApp1.Application.Adapters
{
    public sealed class CsvProductSource(CsvReader reader) : IProductSource
    {
        public List<Product> ReadProducts(string path)
        {
            var products = new List<Product>();
            foreach (var row in reader.ReadRows(path))
            {
                if (!decimal.TryParse(row.Price, out var price) ||
                    !int.TryParse(row.Count, out var count))
                {
                    throw new FormatException($"Некорректная цена или количество в строке CSV {row.LineNumber}.");
                }

                products.Add(new Product { Name = row.Name, Price = price, Count = count });
            }

            return products;
        }
    }
}
