using ARGUS.Domain;
using ARGUS.Interfaces;

namespace ARGUS.Interfaces;

public interface IRiskAssessable
{
    RiskLevel CalculateRisk(ITrackable target);
    RiskLevel GetRiskLevel();
}
