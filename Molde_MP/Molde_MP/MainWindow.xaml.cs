using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Molde_MP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<AvailableItem> AvailableItems { get; set; }
        public List<ShoppingCart> ShoppingCarts { get; set; }

        public class AvailableItem
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }

            public decimal Price { get; set; }
        }

        public class ShoppingCart
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }

            public decimal Price { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();

            AvailableItems = new List<AvailableItem>();
            ShoppingCarts = new List<ShoppingCart>();
            ShoppingCartDataGrid.ItemsSource = ShoppingCarts;

            DataContext = this;

        }

        private void Id_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void name_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void description_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void price_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void clear_Click(object sender, RoutedEventArgs e)
        {
            Id.Clear();
            name.Clear();
            description.Clear();
            price.Clear();
        }

        private void addItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Id.Text) ||
                    string.IsNullOrWhiteSpace(name.Text) ||
                    string.IsNullOrWhiteSpace(description.Text) ||
                    string.IsNullOrWhiteSpace(price.Text))
                {
                    MessageBox.Show("Please fill all fields");
                    return;
                }
                AvailableItems.Add(new AvailableItem
                {
                    ID = int.Parse(Id.Text),
                    Name = name.Text,
                    Description = description.Text,
                    Price = decimal.Parse(price.Text)
                });

                AvailableItemDataGrid.Items.Refresh();

                //empty the textboxes after adding
                Id.Text = "";
                name.Text = "";
                description.Text = "";
                price.Text = "";

                MessageBox.Show("Added Item succesfully!");
            }
            catch
            {
                MessageBox.Show("ID and Price must be a valid number.");
            }
        }

        private void removeItem_Click(object sender, RoutedEventArgs e)
        {
            if (ShoppingCartDataGrid.SelectedItem is ShoppingCart selectedCart)
            {
                ShoppingCarts.Remove(selectedCart);

                ShoppingCartDataGrid.Items.Refresh();

                AvailableItemDataGrid.SelectedItem = null;

                MessageBox.Show("Item removed from cart!");
            }
            else if (AvailableItemDataGrid.SelectedItem is AvailableItem selectedItems)
            {
                AvailableItems.Remove(selectedItems);

                AvailableItemDataGrid.Items.Refresh();

                MessageBox.Show("Item succesfully removed!");
            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }

        private void addtocart_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableItemDataGrid.SelectedItem is AvailableItem selectedItem)
            {
                ShoppingCart newItem = new ShoppingCart
                {
                    ID = selectedItem.ID,
                    Name = selectedItem.Name,
                    Description = selectedItem.Description,
                    Price = selectedItem.Price
                };

                ShoppingCarts.Add(newItem);

                ShoppingCartDataGrid.Items.Refresh();

                MessageBox.Show("Item successfully added to cart!");
            }
            else
            {
                MessageBox.Show("Please select a product first!");
            }

        }

        private void SearchBar(object sender, TextChangedEventArgs e)
        {
            string keyword = search.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                AvailableItemDataGrid.ItemsSource = AvailableItems;
                return;
            }

            var filteredItems = AvailableItems.Where(item =>
                item.ID.ToString().Contains(keyword) ||
                item.Name.ToLower().Contains(keyword) ||
                item.Description.ToLower().Contains(keyword)
            ).ToList();

            AvailableItemDataGrid.ItemsSource = filteredItems;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sort.SelectedItem == null)
                return;

            string selectedSort = ((System.Windows.Controls.ComboBoxItem)sort.SelectedItem).Content.ToString();

            switch (selectedSort)
            {
                case "ID Ascending":
                    AvailableItems = AvailableItems.OrderBy(x => x.ID).ToList();
                    break;

                case "ID Descending":
                    AvailableItems = AvailableItems.OrderByDescending(x => x.ID).ToList();
                    break;

                case "Name A-Z":
                    AvailableItems = AvailableItems.OrderBy(x => x.Name).ToList();
                    break;

                case "Name Z-A":
                    AvailableItems = AvailableItems.OrderByDescending(x => x.Name).ToList();
                    break;

                case "Price Low to High":
                    AvailableItems = AvailableItems.OrderBy(x => x.Price).ToList();
                    break;

                case "Price High to Low":
                    AvailableItems = AvailableItems.OrderByDescending(x => x.Price).ToList();
                    break;
            }

            AvailableItemDataGrid.ItemsSource = null;
            AvailableItemDataGrid.ItemsSource = AvailableItems;
        }
    }
}
