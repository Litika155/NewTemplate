using Microsoft.EntityFrameworkCore;
using NewTemplate.Data;
using NewTemplate.Models;
using NewTemplate.Repositories.Interfaces;

namespace NewTemplate.Repositories.Implementation
{

    public class DetectionRuleRepository : IDetectionRuleRepository
    {
        private readonly FraudShieldDbContext _context;

        public DetectionRuleRepository(FraudShieldDbContext context)
        {
            _context = context;
        }

        public DetectionRule GetById(int id)
        {
            return _context.DetectionRule
                           .Include(r => r.Scenario)            // <-- load Scenario details
                           .FirstOrDefault(r => r.RuleId == id);
        }

        public IEnumerable<DetectionRule> GetAll()
        {
            return _context.DetectionRule
                           .Include(r => r.Scenario)   // <-- load Scenario details
                           .ToList();
        }

        public void Add(DetectionRule rule)
        {
            _context.DetectionRule.Add(rule);
            _context.SaveChanges();
        }

        public void Update(DetectionRule rule)
        {
            _context.DetectionRule.Update(rule);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var rule = _context.DetectionRule.Find(id);
            if (rule != null)
            {
                _context.DetectionRule.Remove(rule);
                _context.SaveChanges();
            }
        }
    }
}
