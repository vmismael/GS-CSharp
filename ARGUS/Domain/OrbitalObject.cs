namespace ARGUS.Domain;

public abstract class OrbitalObject
{
    public string Id { get; protected set; }
    public string Name { get; protected set; }
    public OrbitalPosition Position { get; protected set; }
    public double VelocityKmS { get; protected set; }

    protected OrbitalObject(string id, string name, OrbitalPosition position, double velocityKmS)
    {
        Id = id;
        Name = name;
        Position = position;
        VelocityKmS = velocityKmS;
    }

    public abstract string Describe();

    public virtual string GetStatus() =>
        $"[{Id}] {Name} | Vel: {VelocityKmS:F1} km/s | {Position}";

    public static class OrbitalConstants
    {
        public const double LeoAltitudeKm = 2000.0;
        public const double CriticalRadiusKm = 1.0;
        public const double AverageOrbitalSpeedKmS = 7.8;
    }
}
