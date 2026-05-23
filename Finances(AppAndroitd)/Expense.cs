using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finances_AppAndroitd_
{
    public class Expense
    {
        private string name;
        private decimal amount;
        private DateTime date;

        public Expense(string name, decimal amount, DateTime date)
        {
            this.name = name;
            this.amount = amount;
            this.date = date;
        }

        public string Name { get { return name; } }
        public decimal Amount { get { return amount; } }
        public DateTime Date { get { return date; } }

        public override string ToString()
        {
            return $"{name}: {amount}, Date:{date}";
        }
    }
}
