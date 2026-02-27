using NewTemplate.Models.RiskScore;

namespace NewTemplate.Repositories.Interfaces
{
    public interface IRiskScoreRepository
    {
        IEnumerable<RiskScore> GetAll();
        RiskScore GetById(int id);
        void GenerateRiskScores();
        RiskScore GetByTransactionId(int txnId);
        RiskScore GetByScoreId(int id);
    }
}
