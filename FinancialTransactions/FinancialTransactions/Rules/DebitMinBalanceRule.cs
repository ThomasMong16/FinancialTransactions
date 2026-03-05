using FinancialTransactions.Models;

namespace FinancialTransactions.Rules
{
    public sealed class DebitMinBalanceRule : ITransactionRule
    {
        private readonly decimal _minBalanceAfterDebit;

        public DebitMinBalanceRule(decimal minBalanceAfterDebit = -5_000m)
        {
            _minBalanceAfterDebit = minBalanceAfterDebit;
        }

        public bool IsValid(Transaction transaction, decimal currentBalance, out string? errorMessage)
        {
            errorMessage = null;

            if (transaction is DebitTransaction)
            {
                var newBalance = transaction.ApplyToBalance(currentBalance);
                if (newBalance < _minBalanceAfterDebit)
                {
                    errorMessage = $"Débit refusé : solde {newBalance} < {_minBalanceAfterDebit}.";
                    return false;
                }
            }

            return true;
        }
    }
}