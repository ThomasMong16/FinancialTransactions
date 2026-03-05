using System;

namespace FinancialTransactions.Models
{
    public abstract class Transaction
    {
        public DateTime Date { get; }
        public decimal Amount { get; }
        public string Description { get; }

        protected Transaction(DateTime date, decimal amount, string description)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Le montant doit être positif.");
            Date = date;
            Amount = amount;
            Description = description ?? string.Empty;
        }

        public abstract decimal ApplyToBalance(decimal currentBalance);

        public override string ToString()
            => $"{Date:yyyy-MM-dd} | {GetType().Name} | {Amount} | {Description}";
    }
}