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
using System.Windows.Shapes;
using Kursova4.Data;
using Kursova4.Models;

namespace Kursova4
{
    public partial class AddBudgetWindow : Window
    {
        AppDbContext db = new AppDbContext();

        public AddBudgetWindow()
        {
            InitializeComponent();
            CategoryBox.ItemsSource = db.Categories.ToList();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            bool isValid = true;
            decimal amount = 0; 

            NameError.Text = "";
            AmountError.Text = "";
            CategoryError.Text = "";
            TypeError.Text = "";

            NameBox.BorderBrush = Brushes.Gray;
            AmountBox.BorderBrush = Brushes.Gray;
            CategoryBox.BorderBrush = Brushes.Gray;
            TypeBox.BorderBrush = Brushes.Gray;

            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                NameError.Text = "Введіть назву";
                NameBox.BorderBrush = Brushes.Red;
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(AmountBox.Text) || !decimal.TryParse(AmountBox.Text, out amount))
            {
                AmountError.Text = "Введіть суму";
                AmountBox.BorderBrush = Brushes.Red;
                isValid = false;
            }

            if (CategoryBox.SelectedValue == null)
            {
                CategoryError.Text = "Виберіть категорію";
                CategoryBox.BorderBrush = Brushes.Red;
                isValid = false;
            }

            if (TypeBox.SelectedItem == null)
            {
                TypeError.Text = "Виберіть тип";
                TypeBox.BorderBrush = Brushes.Red;
                isValid = false;
            }

            if (!isValid) return;


            Budget budget = new Budget
            {
                Name = NameBox.Text,
                Amount = amount,
                CategoryId = (int)CategoryBox.SelectedValue,
                Date = DateTime.Now,
                IsIncome = (TypeBox.Text == "Дохід")
            };

            db.Budgets.Add(budget);
            db.SaveChanges();
            Close();
        }
    }
}
