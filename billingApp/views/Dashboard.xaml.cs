using billingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace billingApp.views
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }
        List<Product> products = new List<Product>();

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            Product p = new Product()
            {
                Name = txtName.Text,
                Price = double.Parse(txtPrice.Text),
                Quantity = int.Parse(txtQuantity.Text)
            };

            products.Add(p);

            dataGrid.ItemsSource = null;
            dataGrid.ItemsSource = products;

            CalculateTotal();
        }
        private void CalculateTotal()
        {
            double total = products.Sum(p => p.Total);
            lblTotal.Content = "Total: ₹ " + total;
        }
    }
}
