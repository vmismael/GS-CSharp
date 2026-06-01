using ARGUS.Domain;
using ARGUS.Pipeline;
using ARGUS.Services;

// 1. CABECALHO
Console.WriteLine("================================================");
Console.WriteLine("ARGUS — Adaptive Risk and Guidance for");
Console.WriteLine("        Unified Surveillance");
Console.WriteLine("Global Solution FIAP | C# .NET 8");
Console.WriteLine("================================================\n");

// 2. PIPELINE
var pipeline = new SimulatedPipeline();
pipeline.Run();

var satellites = pipeline.LoadedObjects.OfType<Satellite>().ToList();
var debrisList = pipeline.LoadedObjects.OfType<SpaceDebris>().ToList();

Console.WriteLine($"Satelites carregados : {satellites.Count}");
Console.WriteLine($"Detritos carregados  : {debrisList.Count}\n");

// 3. INVENTARIO
Console.WriteLine("---- INVENTARIO ORBITAL ----");
foreach (var obj in pipeline.LoadedObjects)
{
    Console.WriteLine(obj.GetStatus());
    Console.WriteLine($"  >> {obj.Describe()}");
}

// 4. AVALIACAO DE RISCO
Console.WriteLine("\n---- AVALIACAO DE RISCO ----");
var riskEngine = new RiskEngine();
var alertService = new AlertService(riskEngine);

var criticalAlerts = new List<(CriticalAlert Alert, Satellite Satellite, SpaceDebris Debris)>();

foreach (var satellite in satellites)
{
    foreach (var debris in debrisList)
    {
        Console.WriteLine($"\n  Avaliando {satellite.Name} x {debris.Name}...");
        var alert = alertService.Process(satellite, debris);

        if (alert is CriticalAlert ca)
            criticalAlerts.Add((ca, satellite, debris));
    }
}

// 5. PLANEJAMENTO DE MANOBRAS
Console.WriteLine("\n---- MANOBRAS DE DESVIO ----");
var maneuverPlanner = new ManeuverPlanner();

foreach (var (alert, satellite, debris) in criticalAlerts)
{
    Console.WriteLine($"\n  Planejando manobra para {satellite.Name} (risco com {debris.Name}):");
    maneuverPlanner.PlanAndExecute(satellite, debris);
}

// 6. HISTORICO TEMPORAL
Console.WriteLine("\n---- HISTORICO (ultimos 60 min) ----");
var historyAlerts = riskEngine.GetHistoryInRange(
    DateTime.UtcNow.AddMinutes(-60),
    DateTime.UtcNow
);

if (historyAlerts.Count == 0)
{
    Console.WriteLine("  Nenhum alerta no periodo.");
}
else
{
    foreach (var alert in historyAlerts)
        Console.WriteLine($"  [{alert.OccurredAt:dd/MM/yyyy HH:mm:ss} UTC] {alert.Describe()}");
}

// 7. SUMARIO FINAL
Console.WriteLine("\n---- SUMARIO ----");
alertService.PrintSummary();
Console.WriteLine("\nMonitoramento concluido. Frota segura.");
