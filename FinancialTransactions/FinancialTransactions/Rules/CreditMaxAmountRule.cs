using FinancialTransactions.Models;

namespace FinancialTransactions.Rules
{
    public sealed class CreditMaxAmountRule : ITransactionRule
    {
        private readonly decimal _maxCreditAmount;

        public CreditMaxAmountRule(decimal maxCreditAmount = 10_000m)
        {
            _maxCreditAmount = maxCreditAmount;
        }

        public bool IsValid(Transaction transaction, decimal currentBalance, out string? errorMessage)
        {
            errorMessage = null;

            if (transaction is CreditTransaction && transaction.Amount > _maxCreditAmount)
            {
                errorMessage = $"Crédit refusé : montant {transaction.Amount} > {_maxCreditAmount}.";
                return false;
            }

            return true;
        }
    }
}