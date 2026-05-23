using System;
namespace ExpenseTracker.Models
{
    public class Expense
    {
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsRequired { get; set; }
    }
}