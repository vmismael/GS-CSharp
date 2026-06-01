using ARGUS.Domain;

namespace ARGUS.Services;

public class ManeuverPlanner
{
    public OrbitalPosition CalculateEvasionVector(Satellite satellite, SpaceDebris debris)
    {
        var current = satellite.GetPosition();
        return new OrbitalPosition(
            current.X + 5.0,
            current.Y + 5.0,
            current.Z,
            DateTime.UtcNow
        );
    }

    public string FormatVector(OrbitalPosition original, OrbitalPosition evaded)
    {
        double dx = evaded.X - original.X;
        double dy = evaded.Y - original.Y;
        double dz = evaded.Z - original.Z;
        return $"dX={dx:+0.0;-0.0} dY={dy:+0.0;-0.0} dZ={dz:+0.0;-0.0} km";
    }

    public void PlanAndExecute(Satellite satellite, SpaceDebris debris)
    {
        if (!satellite.CanManeuver())
        {
            Console.WriteLine($"  [AVISO] {satellite.Name} nao pode executar manobra (combustivel={satellite.FuelRemainingKg:F1}kg, ativa={satellite.IsManeuverActive}).");
            return;
        }

        var original = satellite.GetPosition();
        var newPosition = CalculateEvasionVector(satellite, debris);

        try
        {
            satellite.ExecuteManeuver(newPosition);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [ERRO] Falha ao executar manobra em {satellite.Name}: {ex.Message}");
            return;
        }

        string vector = FormatVector(original, newPosition);
        var maneuverAlert = new ManeuverAlert(
            Guid.NewGuid().ToString("N")[..8],
            satellite.Id,
            debris.Id,
            vector
        );
        Console.WriteLine($"  [{maneuverAlert.OccurredAt:dd/MM/yyyy HH:mm:ss} UTC] {maneuverAlert.Describe()}");
    }
}
