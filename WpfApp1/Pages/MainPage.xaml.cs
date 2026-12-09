using System.ComponentModel;
using System.IO;
using WpfApp1.Application;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using WpfApp1.Models;

namespace WpfApp1.Pages
{
    public partial class MainPage : Page, INotifyPropertyChanged
    {
        private readonly CatalogFacade catalog = new();
        public ObservableCollection<Product> product => ProductList.Instance.List;
        public CatalogResult result { get; private set; }
        public event PropertyChangedEventHandler? PropertyChanged;

        public MainPage()
        {
            result = catalog.GetResult();
            InitializeComponent();
        }

        private void Border_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is not string[] files)
            {
                return;
            }

            foreach (var file in files)
            {
                try
                {
                    catalog.Load(file);
                    result = catalog.GetResult();
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(result)));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось прочитать файл «{Path.GetFileName(file)}».\n{ex.Message}");
                }
            }

            e.Handled = true;
        }

        private void Border_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }
    }
}
