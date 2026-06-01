namespace ARGUS.Domain;

public partial class Satellite
{
    public bool CanManeuver() => FuelRemainingKg > 0 && !IsManeuverActive;

    public void ExecuteManeuver(OrbitalPosition targetPosition)
    {
        if (!CanManeuver())
            throw new InvalidOperationException($"Satelite {Name} nao pode executar manobra: combustivel={FuelRemainingKg:F1}kg, manobra ativa={IsManeuverActive}");

        IsManeuverActive = true;
        UpdateTrajectory(targetPosition);
        FuelRemainingKg -= 12.5;
    }
}
