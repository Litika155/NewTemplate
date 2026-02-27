using NewTemplate.Models.RiskScore;
using System.Transactions;

namespace NewTemplate.Service.Interfaces
{
    public interface IRiskScoreService
    {
        IEnumerable<RiskScore> GetAllRiskScores();
        RiskScore GetRiskScoreByTransactionId(int txnId);
        RiskScore GetRiskScoreByScoreId(int id);
        void GenerateRiskScores();
        Transaction GetTransactionById(int txnId);
    }
}
