using System;

namespace FinancialTransactions.Models
{
    public sealed class DebitTransaction : Transaction
    {
        public DebitTransaction(DateTime date, decimal amount, string description)
            : base(date, amount, description) { }

        public override decimal ApplyToBalance(decimal currentBalance)
            => currentBalance - Amount;
    }
}