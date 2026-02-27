using NewTemplate.Models;

namespace NewTemplate.Repositories.Interfaces
{

    public interface IScenarioRepository
    {
        Scenario GetById(int id);
        IEnumerable<Scenario> GetAll();
        void Add(Scenario scenario);
        void Update(Scenario scenario);
        void Delete(int id);
    }
}