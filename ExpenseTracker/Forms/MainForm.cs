using ExpenseTracker.Models;
using ExpenseTracker.Services;
using ExpenseTracker.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ExpenseTracker
{
    public partial class MainForm : Form
    {
        private List<Expense> expenses;
        private decimal budgetLimit = 50000;
        public MainForm()
        {
            InitializeComponent();
            expenses = DataService.Load();
            comboBoxFilter.Items.Add("Все");
            comboBoxFilter.Items.AddRange(new string[]
            {
                "Еда",
                "Транспорт",
                "Развлечения",
                "Здоровье",
                "Остальное"
            });

            comboBoxFilter.SelectedIndex = 0;

            UpdateGrid();
            UpdateBudgetInfo();
        }

        private void UpdateGrid()
        {
            var selectedMonth = dateTimePickerMonth.Value;

            var filtered = expenses.Where(x =>
                x.Date.Month == selectedMonth.Month &&
                x.Date.Year == selectedMonth.Year);

            if (comboBoxFilter.Text != "Все")
            {
                filtered = filtered.Where(x =>
                    x.Category == comboBoxFilter.Text);
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filtered.ToList();
        }

        private void UpdateBudgetInfo()
        {
            budgetLimit = numericBudget.Value;

            var selectedMonth = dateTimePickerMonth.Value;

            decimal total = expenses
                .Where(x =>
                    x.Date.Month == selectedMonth.Month &&
                    x.Date.Year == selectedMonth.Year)
                .Sum(x => x.Amount);

            labelBudget.Text =
                $"{total} / {budgetLimit}";

            int percent = 0;

            if (budgetLimit > 0)
            {
                percent = (int)((total / budgetLimit) * 100);

                if (percent > 100)
                    percent = 100;
            }

            progressBar1.Value = percent;

            if (total > budgetLimit)
            {
                this.BackColor = System.Drawing.Color.LightCoral;

                MessageBox.Show(
                    "Лимит бюджета превышен!");
            }
            else
            {
                this.BackColor = System.Drawing.Color.White;
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            ExpenseForm form = new ExpenseForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                expenses.Add(form.Expense);

                DataService.Save(expenses);

                UpdateGrid();
                UpdateBudgetInfo();
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            Expense selected =
                (Expense)dataGridView1.CurrentRow.DataBoundItem;

            ExpenseForm form =
                new ExpenseForm(selected);

            if (form.ShowDialog() == DialogResult.OK)
            {
                int index = expenses.IndexOf(selected);

                expenses[index] = form.Expense;

                DataService.Save(expenses);

                UpdateGrid();
                UpdateBudgetInfo();
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            Expense selected =
                (Expense)dataGridView1.CurrentRow.DataBoundItem;

            expenses.Remove(selected);

            DataService.Save(expenses);

            UpdateGrid();
            UpdateBudgetInfo();
        }

        private void comboBoxFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            UpdateGrid();
        }

        private void dateTimePickerMonth_ValueChanged(
            object sender, EventArgs e)
        {
            UpdateGrid();
            UpdateBudgetInfo();
        }

        private void numericBudget_ValueChanged(
            object sender, EventArgs e)
        {
            UpdateBudgetInfo();
        }

        private void buttonClearMonth_Click(
            object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Удалить все траты за месяц?",
                "Подтверждение",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                var selectedMonth = dateTimePickerMonth.Value;

                expenses.RemoveAll(x =>
                    x.Date.Month == selectedMonth.Month &&
                    x.Date.Year == selectedMonth.Year);

                DataService.Save(expenses);

                UpdateGrid();
                UpdateBudgetInfo();
            }
        }

        private void buttonStatistics_Click(
            object sender, EventArgs e)
        {
            StatisticsForm form =
                new StatisticsForm(expenses);

            form.ShowDialog();
        }
    }
}