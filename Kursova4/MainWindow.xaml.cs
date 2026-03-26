using System.Text;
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
using Microsoft.EntityFrameworkCore;

namespace Kursova4
{
    public partial class MainWindow : Window
    {
        AppDbContext db = new AppDbContext();

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new BudgetPage());
        }

        private void Categories_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CategoriesPage());
        }

        private void Budget_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new BudgetPage());
        }

        private void Statistic_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StatisticPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {

        }

        private void MainFrame_Navigated_1(object sender, NavigationEventArgs e)
        {

        }

        private void MainFrame_Navigated_2(object sender, NavigationEventArgs e)
        {

        }
    }
}