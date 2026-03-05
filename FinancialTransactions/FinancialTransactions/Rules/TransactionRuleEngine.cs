using System.Collections.Generic;
using FinancialTransactions.Models;

namespace FinancialTransactions.Rules
{
    public sealed class TransactionRuleEngine
    {
        private readonly List<ITransactionRule> _rules = new();

        public TransactionRuleEngine AddRule(ITransactionRule rule)
        {
            _rules.Add(rule);
            return this;
        }

        public bool Validate(Transaction transaction, decimal currentBalance, out List<string> errors)
        {
            errors = new List<string>();

            foreach (var rule in _rules)
            {
                if (!rule.IsValid(transaction, currentBalance, out var msg) && !string.IsNullOrWhiteSpace(msg))
                {
                    errors.Add(msg);
                }
            }

            return errors.Count == 0;
        }
    }
}