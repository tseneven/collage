using WpfApp1.Models;

namespace WpfApp1.Application
{
    public interface IProductSource
    {
        List<Product> ReadProducts(string path);
    }
}
