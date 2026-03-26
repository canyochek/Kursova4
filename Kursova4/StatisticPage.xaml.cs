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
using LiveCharts;
using LiveCharts.Wpf;
using Microsoft.EntityFrameworkCore;

namespace Kursova4
{
    public partial class StatisticPage : Page
    {
        AppDbContext db = new AppDbContext();

        public StatisticPage()
        {
            InitializeComponent();
            LoadStatistics();
            LoadChart();
        }

        private void LoadStatistics()
        {
            var budgets = db.Budgets.ToList();

            var expenses = budgets
                .Where(b => !b.IsIncome)
                .Sum(b => b.Amount);

            var income = budgets
                .Where(b => b.IsIncome)
                .Sum(b => b.Amount);

            var balance = income - expenses;

            ExpenseText.Text = expenses.ToString() + " грн";
            IncomeText.Text = income.ToString() + " грн";
            BalanceText.Text = balance.ToString() + " грн";
        }
        private void LoadChart()
        {
            var budgets = db.Budgets
                .Include(b => b.Category)
                .ToList();

            var expenses = budgets
                .Where(b => !b.IsIncome)
                .GroupBy(b => b.Category.Name)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(b => b.Amount)
                })
                .ToList();

            var income = budgets
                .Where(b => b.IsIncome)
                .Sum(b => b.Amount);

            SeriesCollection series = new SeriesCollection();

            foreach (var item in expenses)
            {
                series.Add(new PieSeries
                {
                    Title = item.Category,
                    Values = new ChartValues<decimal> { item.Total },
                    DataLabels = true,
                    PushOut = 0 
                });
            }

            if (income > 0)
            {
                series.Add(new PieSeries
                {
                    Title = "Дохід",
                    Values = new ChartValues<decimal> { income },
                    DataLabels = true,
                    Fill = System.Windows.Media.Brushes.Green,
                    PushOut = 0
                });
            }

            ExpenseChart.Series = series;
        }
    }
}
