using System.Collections.Generic;
using FinancialTransactions.Models;
using FinancialTransactions.Rules;

namespace FinancialTransactions.Services
{
    public sealed class TransactionService
    {
        private readonly List<Transaction> _transactions = new();
        private readonly TransactionRuleEngine _ruleEngine;

        public decimal Balance { get; private set; }
        public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

        public TransactionService(TransactionRuleEngine ruleEngine, decimal initialBalance = 0m)
        {
            _ruleEngine = ruleEngine;
            Balance = initialBalance;
        }

        public bool CanAdd(Transaction transaction, out List<string> errors)
            => _ruleEngine.Validate(transaction, Balance, out errors);

        public bool AddTransaction(Transaction transaction, out List<string> errors)
        {
            if (!CanAdd(transaction, out errors))
                return false;

            Balance = transaction.ApplyToBalance(Balance);
            _transactions.Add(transaction);
            return true;
        }
    }
}