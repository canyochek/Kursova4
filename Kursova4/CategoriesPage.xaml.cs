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
using Kursova4.Data;
using Kursova4.Models;

namespace Kursova4
{
    public partial class CategoriesPage : Page
    {
        AppDbContext db = new AppDbContext();

        public CategoriesPage()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            CategoriesGrid.ItemsSource = db.Categories.ToList();
        }

        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Введіть назву категорії",
                "Нова категорія",
                "");

            if (!string.IsNullOrWhiteSpace(name))
            {
                var category = new Models.Categories();
                category.Name = name;

                db.Categories.Add(category);
                db.SaveChanges();

                LoadCategories();
            }
        }

        private void DeleteCategories_Click(object sender, RoutedEventArgs e)
        {
            var selectedCategory = CategoriesGrid.SelectedItem as Categories;

            if (selectedCategory == null)
            {
                MessageBox.Show("Виберіть категорію!");
                return;
            }

            bool isUsed = db.Budgets.Any(b => b.CategoryId == selectedCategory.Id);

            if (isUsed)
            {
                MessageBox.Show("Цю категорію не можна видалити, бо вона використовується!");
                return;
            }

            var result = MessageBox.Show("Ви впевнені?", "Підтвердження",
                MessageBoxButton.YesNo);

            if (result != MessageBoxResult.Yes)
                return;

            db.Categories.Remove(selectedCategory);
            db.SaveChanges();

            LoadCategories();
        }
    }
}
