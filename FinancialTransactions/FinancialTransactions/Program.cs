using System;
using FinancialTransactions.Models;
using FinancialTransactions.Rules;
using FinancialTransactions.Services;

namespace FinancialTransactions
{
    internal class Program
    {
        static void Main()
        {
            var engine = new TransactionRuleEngine()
                .AddRule(new CreditMaxAmountRule(10_000m))
                .AddRule(new DebitMinBalanceRule(-5_000m));

            var service = new TransactionService(engine, initialBalance: 0m);

            TryAdd(service, new CreditTransaction(DateTime.Today, 2_000m, "Vente"));
            TryAdd(service, new CreditTransaction(DateTime.Today, 15_000m, "Crédit trop grand"));
            TryAdd(service, new DebitTransaction(DateTime.Today, 3_000m, "Achat matériel"));
            TryAdd(service, new DebitTransaction(DateTime.Today, 10_000m, "Débit qui fait passer sous -5000"));

            Console.WriteLine();
            Console.WriteLine($"Solde final : {service.Balance}");
            Console.WriteLine("Transactions :");
            foreach (var t in service.Transactions)
                Console.WriteLine(" - " + t);
        }

        private static void TryAdd(TransactionService service, Transaction tx)
        {
            Console.WriteLine($"Ajout: {tx}");
            if (service.AddTransaction(tx, out var errors))
            {
                Console.WriteLine($"  OK -> Nouveau solde: {service.Balance}");
            }
            else
            {
                Console.WriteLine("  REFUSÉ :");
                foreach (var e in errors) Console.WriteLine("   - " + e);
            }
        }
    }
}