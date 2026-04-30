using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace expenseTracker.Domain.Entities
{
    public class Expense
    {

        public Guid Id { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        // Foreign Keys
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }

        // Navigation Properties
        public User User { get; set; } = null!;
        public Category Category { get; set; } = null!;

    }
}
