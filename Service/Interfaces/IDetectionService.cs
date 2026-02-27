using NewTemplate.Models;

namespace NewTemplate.Service.Interfaces
{
    public interface IDetectionRuleService
    {
        DetectionRule GetRuleById(int id);
        IEnumerable<DetectionRule> GetAllRules();
        void CreateRule(DetectionRule rule);
        void UpdateRule(DetectionRule rule);
        void DeleteRule(int id);
    }
}