using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace expenseTracker.Domain.Entities
{
    public class Category
    {

        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
