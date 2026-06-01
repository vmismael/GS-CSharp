namespace ARGUS.Domain;

public abstract class Alert
{
    public string AlertId { get; protected set; }
    public RiskLevel Level { get; protected set; }
    public string SatelliteId { get; protected set; }
    public string DebrisId { get; protected set; }
    public DateTime OccurredAt { get; protected set; }

    protected Alert(string alertId, string satelliteId, string debrisId)
    {
        AlertId = alertId;
        SatelliteId = satelliteId;
        DebrisId = debrisId;
        OccurredAt = DateTime.UtcNow;
    }

    public abstract string Describe();
}

public class ProximityAlert : Alert
{
    public ProximityAlert(string alertId, string satelliteId, string debrisId)
        : base(alertId, satelliteId, debrisId)
    {
        Level = RiskLevel.Warning;
    }

    public override string Describe() =>
        $"ALERTA DE PROXIMIDADE: {SatelliteId} detectou {DebrisId}";
}

public class CriticalAlert : Alert
{
    public double DistanceKm { get; private set; }

    public CriticalAlert(string alertId, string satelliteId, string debrisId, double distanceKm)
        : base(alertId, satelliteId, debrisId)
    {
        Level = RiskLevel.Critical;
        DistanceKm = distanceKm;
    }

    public override string Describe() =>
        $"RISCO CRITICO: {SatelliteId} a {DistanceKm:F3} km de {DebrisId}";
}

public class ManeuverAlert : Alert
{
    public string ManeuverVector { get; private set; }

    public ManeuverAlert(string alertId, string satelliteId, string debrisId, string maneuverVector)
        : base(alertId, satelliteId, debrisId)
    {
        Level = RiskLevel.Warning;
        ManeuverVector = maneuverVector;
    }

    public override string Describe() =>
        $"MANOBRA EXECUTADA: {SatelliteId} desviou para {ManeuverVector}";
}
