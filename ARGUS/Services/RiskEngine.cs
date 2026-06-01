using ARGUS.Domain;
using ARGUS.Exceptions;
using ARGUS.Interfaces;

namespace ARGUS.Services;

public class RiskEngine : IRiskAssessable
{
    private RiskLevel _currentRisk = RiskLevel.Unknown;
    private readonly List<Alert> _alertHistory = new();

    private static double CalculateDistance(OrbitalPosition a, OrbitalPosition b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;
        double dz = a.Z - b.Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public Alert? Evaluate(Satellite satellite, SpaceDebris debris)
    {
        if (satellite is null) throw new OrbitalDataException("Satellite nao pode ser null.");
        if (debris is null) throw new OrbitalDataException("SpaceDebris nao pode ser null.");

        double distance = CalculateDistance(satellite.GetPosition(), debris.GetPosition());
        Alert? alert = null;

        if (distance < OrbitalObject.OrbitalConstants.CriticalRadiusKm)
        {
            alert = new CriticalAlert(
                Guid.NewGuid().ToString("N")[..8],
                satellite.Id,
                debris.Id,
                distance
            );
            _currentRisk = RiskLevel.Critical;
        }
        else if (distance < 5.0)
        {
            alert = new ProximityAlert(
                Guid.NewGuid().ToString("N")[..8],
                satellite.Id,
                debris.Id
            );
            _currentRisk = RiskLevel.Warning;
        }
        else
        {
            _currentRisk = RiskLevel.Safe;
        }

        if (alert is not null)
            _alertHistory.Add(alert);

        return alert;
    }

    public RiskLevel CalculateRisk(ITrackable target)
    {
        var refPos = new OrbitalPosition(0, 0, 0, DateTime.UtcNow);
        double distance = CalculateDistance(target.GetPosition(), refPos);

        return distance < OrbitalObject.OrbitalConstants.CriticalRadiusKm
            ? RiskLevel.Critical
            : distance < 5.0
                ? RiskLevel.Warning
                : RiskLevel.Safe;
    }

    public RiskLevel GetRiskLevel() => _currentRisk;

    public IReadOnlyList<Alert> GetHistory() => _alertHistory.AsReadOnly();

    public IReadOnlyList<Alert> GetHistoryInRange(DateTime from, DateTime to) =>
        _alertHistory
            .Where(a => a.OccurredAt >= from && a.OccurredAt <= to)
            .ToList()
            .AsReadOnly();
}
