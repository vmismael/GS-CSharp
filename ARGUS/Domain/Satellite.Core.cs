using ARGUS.Interfaces;

namespace ARGUS.Domain;

public partial class Satellite : OrbitalObject, ITrackable
{
    public string Operator { get; private set; }
    public double FuelRemainingKg { get; protected set; }
    public bool IsManeuverActive { get; protected set; }

    public Satellite(string id, string name, string operatorName, double fuelKg, OrbitalPosition position, double velocityKmS = OrbitalConstants.AverageOrbitalSpeedKmS)
        : base(id, name, position, velocityKmS)
    {
        Operator = operatorName;
        FuelRemainingKg = fuelKg;
        IsManeuverActive = false;
    }

    public OrbitalPosition GetPosition() => Position;

    public double GetVelocity() => VelocityKmS;

    public void UpdateTrajectory(OrbitalPosition newPosition)
    {
        Position = newPosition;
    }

    public override string Describe() =>
        $"Satelite: {Name} | Operador: {Operator} | Combustivel: {FuelRemainingKg:F1} kg";
}
