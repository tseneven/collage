using WpfApp1.Application.Adapters;
using WpfApp1.Application.FileReaders;
using WpfApp1.Models;

namespace WpfApp1.Application
{
    public class CatalogFacade
    {
        public void Load(string path)
        {
            IProductSource source = GetFileFormat(path) switch
            {
                "json" => new JsonProductSource(new JsonReader()),
                "csv" => new CsvProductSource(new CsvReader()),
                _ => throw new Exception("Поддерживаются только файлы CSV и JSON.")
            };

            var importedProducts = source.ReadProducts(path);
            foreach (var product in importedProducts)
            {
                if (string.IsNullOrWhiteSpace(product.Name) || product.Price < 0 || product.Count < 0)
                {
                    throw new Exception($"У товара «{product.Name}» должно быть название, а цена и количество должны быть неотрицательными.");
                }
            }

            foreach (var product in importedProducts)
            {
                ProductList.Instance.List.Add(product);
            }
        }

        public CatalogResult GetResult()
        {
            return CalculateTotals(ProductList.Instance.List.ToList());
        }

        private static CatalogResult CalculateTotals(List<Product> products)
        {
            return new CatalogResult(
                ProductList.Instance.List.Sum(product => (long)product.Count),
                ProductList.Instance.List.Sum(product => product.Price * product.Count));
        }

        private static string GetFileFormat(string path)
        {
            return path.Split('.').Last().ToLowerInvariant();
        }
    }

    public record CatalogResult(long TotalCount, decimal TotalValue);
}
