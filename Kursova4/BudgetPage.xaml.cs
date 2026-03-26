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
using Microsoft.EntityFrameworkCore;


namespace Kursova4
{
    public partial class BudgetPage : Page
    {
        AppDbContext db = new AppDbContext();

        public BudgetPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            ProductsGrid.ItemsSource = db.Budgets.ToList();
        }

        private void AddBudget_Click(object sender, RoutedEventArgs e)
        {
            AddBudgetWindow window = new AddBudgetWindow();
            window.ShowDialog();

            LoadData();
        }

        private void DeleteBudget_Click(object sender, RoutedEventArgs e)
        {
            var selected = ProductsGrid.SelectedItem as Models.Budget;

            if (selected != null)
            {
                db.Budgets.Remove(selected);
                db.SaveChanges();
                LoadData();
            }
        }
    }
}
