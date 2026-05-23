using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Finances_AppAndroitd_
{
    public class ExpenseTracker
    {
        private static ExpenseTracker? instance;
        private ObservableCollection<Expense> Expenses;

        public ObservableCollection<Expense> GetExpenses() { return Expenses; } 

        private ExpenseTracker()
        {
            Expenses = new ObservableCollection<Expense>();
            LoadExpenses();
        }

        public static ExpenseTracker GetInstance()
        {

            if (instance == null)
            {
                instance = new ExpenseTracker();
            }
            return instance;
        }

        public void Add(Expense expense)
        {
            Expenses.Add(expense);
            SaveExpenses();
        }

        public void SaveExpenses()
        {

            string expenses = JsonSerializer.Serialize(Expenses);
            string path = Path.Combine(FileSystem.AppDataDirectory, "expenses.json");

            File.WriteAllText(path, expenses);
        }

        public void LoadExpenses()
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, "expenses.json");

            if (!File.Exists(path))
                return;

            try
            {
                string json = File.ReadAllText(path);
                var list = JsonSerializer.Deserialize<List<Expense>>(json);

                if (list == null)
                    return;

                Expenses.Clear();
                foreach (var expense in list)
                {
                    Expenses.Add(expense);
                }
            }
            catch
            {
                Expenses.Clear();
            }
        }

        public void Delete()
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, "expenses.json");
            if (!File.Exists(path)) return;

            string json = File.ReadAllText(path);
            var list = JsonSerializer.Deserialize<List<Expense>>(json);

            if (list == null)
                return;

            Expenses.Clear();
            SaveExpenses();
        }

        public void WriteAll()
        {
            foreach (var expense in Expenses)
                Console.WriteLine(expense);
        }
    }
}