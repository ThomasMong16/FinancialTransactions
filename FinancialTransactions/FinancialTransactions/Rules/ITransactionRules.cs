using FinancialTransactions.Models;

namespace FinancialTransactions.Rules
{
    public interface ITransactionRule
    {
        bool IsValid(Transaction transaction, decimal currentBalance, out string? errorMessage);
    }
}