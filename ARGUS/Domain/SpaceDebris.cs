using ARGUS.Interfaces;

namespace ARGUS.Domain;

public class SpaceDebris : OrbitalObject, ITrackable
{
    public double SizeMeters { get; private set; }
    public string Origin { get; private set; }
    public RiskLevel RiskIndex { get; private set; }

    public SpaceDebris(string id, double sizeMeters, string origin, OrbitalPosition position, double velocityKmS = OrbitalConstants.AverageOrbitalSpeedKmS)
        : base(id, $"DEBRIS-{id}", position, velocityKmS)
    {
        SizeMeters = sizeMeters;
        Origin = origin;
        RiskIndex = RiskLevel.Unknown;
    }

    public OrbitalPosition GetPosition() => Position;

    public double GetVelocity() => VelocityKmS;

    public void UpdateTrajectory(OrbitalPosition newPosition)
    {
        Position = newPosition;
    }

    public override string Describe() =>
        $"Detrito: {Name} | Tamanho: {SizeMeters:F2}m | Origem: {Origin}";
}
