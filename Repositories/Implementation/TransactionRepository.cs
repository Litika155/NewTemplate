using System.Collections.Generic;
using System.Linq;
using NewTemplate.Data;
using NewTemplate.Models;
using NewTemplate.Repositories.Interfaces;

namespace NewTemplate.Repositories.Implementations
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly FraudShieldDbContext _context;

        public TransactionRepository(FraudShieldDbContext context)
        {
            _context = context;
        }

        // Use the singular DbSet name "Transaction"
        public IEnumerable<Transaction> GetAll() => _context.Transaction.ToList();

        // EF Core's Find works on DbSet<Transaction>
        public Transaction GetById(int id) => _context.Transaction.Find(id);

        public void Add(Transaction transaction)
        {
            _context.Transaction.Add(transaction);
            _context.SaveChanges();
        }

        public void Update(Transaction transaction)
        {
            _context.Transaction.Update(transaction);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var transaction = _context.Transaction.Find(id);
            if (transaction != null)
            {
                _context.Transaction.Remove(transaction);
                _context.SaveChanges();
            }
        }
    }
}
