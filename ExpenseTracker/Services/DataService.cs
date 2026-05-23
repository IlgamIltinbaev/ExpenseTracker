using ExpenseTracker.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ExpenseTracker.Services
{
    public static class DataService
    {
        private static string filePath = "expenses.json";

        public static void Save(List<Expense> expenses)
        {
            string json = JsonSerializer.Serialize(expenses,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(filePath, json);
        }

        public static List<Expense> Load()
        {
            if (!File.Exists(filePath))
                return new List<Expense>();

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<Expense>>(json);
        }
    }
}