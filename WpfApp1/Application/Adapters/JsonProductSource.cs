using WpfApp1.Application.FileReaders;
using WpfApp1.Models;

namespace WpfApp1.Application.Adapters
{
    public sealed class JsonProductSource(JsonReader reader) : IProductSource
    {
        public List<Product> ReadProducts(string path)
        {
            return reader.Read(path).Select(product => new Product
            {
                Name = product.Name,
                Price = product.Price,
                Count = product.Count
            }).ToList();
        }
    }
}
