using ExpenseTracker.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ExpenseTracker.Forms
{
    public partial class StatisticsForm : Form
    {
        public StatisticsForm(List<Expense> expenses)
        {
            InitializeComponent();

            LoadStatistics(expenses);
        }

        private void LoadStatistics(List<Expense> expenses)
        {
            var statistics = expenses
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Категория = g.Key,
                    Сумма = g.Sum(x => x.Amount)
                })
                .ToList();

            dataGridViewStatistics.DataSource = statistics;
        }
    }
}