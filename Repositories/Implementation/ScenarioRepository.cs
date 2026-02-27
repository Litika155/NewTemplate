using NewTemplate.Data;
using NewTemplate.Models;
using NewTemplate.Repositories.Interfaces;

namespace NewTemplate.Repositories.Implementation
{
    public class ScenarioRepository : IScenarioRepository
    {
        private readonly FraudShieldDbContext _context;

        public ScenarioRepository(FraudShieldDbContext context)
        {
            _context = context;
        }

        public Scenario GetById(int id) => _context.Scenarios.Find(id);

        public IEnumerable<Scenario> GetAll() => _context.Scenarios.ToList();

        public void Add(Scenario scenario)
        {
            _context.Scenarios.Add(scenario);
            _context.SaveChanges();
        }

        public void Update(Scenario scenario)
        {
            _context.Scenarios.Update(scenario);
            _context.SaveChanges();
        }


        public void Delete(int id)
        {
            var scenario = _context.Scenarios.Find(id);
            if (scenario != null)
            {
                _context.Scenarios.Remove(scenario);
                _context.SaveChanges();
            }
        }
    }
}