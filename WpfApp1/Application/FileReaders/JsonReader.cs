using System.IO;
using System.Text.Json;

namespace WpfApp1.Application.FileReaders
{
    public class JsonReader
    {
        public List<ProductFromJson> Read(string path)
        {
            string content = File.ReadAllText(path);
            var products = JsonSerializer.Deserialize<List<ProductFromJson>>(content);
            if (products is null || products.Any(product => product is null))
            {
                throw new JsonException("Ожидался JSON-массив товаров.");
            }

            return products;
        }
    }

    public record ProductFromJson(string Name, decimal Price, int Count);
}
