using ARGUS.Domain;
using ARGUS.Interfaces;

namespace ARGUS.Services;

public class AlertService
{
    private readonly IRiskAssessable _riskEngine;
    private readonly List<Alert> _emittedAlerts = new();

    public AlertService(IRiskAssessable riskEngine)
    {
        _riskEngine = riskEngine;
    }

    public Alert? Process(Satellite satellite, SpaceDebris debris)
    {
        _riskEngine.CalculateRisk(satellite);

        Alert? alert = null;
        if (_riskEngine is RiskEngine engine)
            alert = engine.Evaluate(satellite, debris);

        if (alert is not null)
        {
            _emittedAlerts.Add(alert);
            Console.WriteLine($"  [{alert.OccurredAt:dd/MM/yyyy HH:mm:ss} UTC] {alert.Describe()}");
        }

        return alert;
    }

    public void PrintSummary()
    {
        Console.WriteLine($"\nTotal de alertas emitidos: {_emittedAlerts.Count}");

        var grouped = _emittedAlerts
            .GroupBy(a => a.Level)
            .OrderByDescending(g => g.Key);

        foreach (var group in grouped)
            Console.WriteLine($"  {group.Key}: {group.Count()}");
    }
}
