using ExpenseTracker.Models;
using System;
using System.Windows.Forms;

namespace ExpenseTracker.Forms
{
    public partial class ExpenseForm : Form
    {
        public Expense Expense { get; private set; }

        public ExpenseForm(Expense expense = null)
        {
            InitializeComponent();

            comboBoxCategory.Items.AddRange(new string[]
            {
                "Еда",
                "Транспорт",
                "Развлечения",
                "Здоровье",
                "Остальное"
            });

            if (expense != null)
            {
                Expense = expense;

                textBoxTitle.Text = expense.Title;
                numericAmount.Value = expense.Amount;
                comboBoxCategory.Text = expense.Category;
                dateTimePicker.Value = expense.Date;
                checkBoxRequired.Checked = expense.IsRequired;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }

            Expense = new Expense
            {
                Title = textBoxTitle.Text,
                Amount = numericAmount.Value,
                Category = comboBoxCategory.Text,
                Date = dateTimePicker.Value,
                IsRequired = checkBoxRequired.Checked
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}