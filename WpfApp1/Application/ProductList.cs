using System.Collections.ObjectModel;
using WpfApp1.Models;

namespace WpfApp1.Application
{
    public class ProductList
    {
        private ProductList() { }

        public static ProductList Instance { get; private set; } = new();
        public ObservableCollection<Product> List = new();
    }
}
