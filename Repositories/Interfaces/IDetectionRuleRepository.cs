using NewTemplate.Models;

namespace NewTemplate.Repositories.Interfaces
{
    public interface IDetectionRuleRepository
    {
        DetectionRule GetById(int id);
        IEnumerable<DetectionRule> GetAll();
        void Add(DetectionRule rule);
        void Update(DetectionRule rule);
        void Delete(int id);
    }
}