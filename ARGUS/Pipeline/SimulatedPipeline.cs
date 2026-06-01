using ARGUS.Domain;
using ARGUS.Exceptions;

namespace ARGUS.Pipeline;

public class SimulatedPipeline : DataPipeline
{
    protected override List<OrbitalObject> Fetch()
    {
        var now = DateTime.UtcNow;

        // ISS-SIM em (0,0,0) e DEBRIS-D001 em (0.5,0.3,0.2) → dist ≈ 0.62 km → CriticalAlert
        // STARLINK-001 em (10,10,10) e DEBRIS-D002 em (10,13,10) → dist = 3 km → ProximityAlert
        return new List<OrbitalObject>
        {
            new Satellite("ISS-SIM", "ISS Simulado", "NASA/ROSKOSMOS", 850.0,
                new OrbitalPosition(0.0, 0.0, 0.0, now)),

            new Satellite("STARLINK-001", "Starlink Alpha", "SpaceX", 320.0,
                new OrbitalPosition(10.0, 10.0, 10.0, now)),

            new Satellite("ARGUS-SAT-01", "ARGUS Sentinel", "Labsync", 500.0,
                new OrbitalPosition(100.0, 200.0, 50.0, now)),

            new SpaceDebris("D001", 0.15, "Foguete Russo SL-16",
                new OrbitalPosition(0.5, 0.3, 0.2, now)),

            new SpaceDebris("D002", 0.42, "Satelite Inativo COSMOS",
                new OrbitalPosition(10.0, 13.0, 10.0, now)),

            new SpaceDebris("D003", 0.08, "Fragmento Fengyun-1C",
                new OrbitalPosition(300.0, 400.0, 100.0, now)),

            new SpaceDebris("D004", 1.20, "Estagio Superior Delta IV",
                new OrbitalPosition(500.0, 500.0, 500.0, now)),
        };
    }

    protected override List<OrbitalObject> Parse(List<OrbitalObject> raw) => raw;

    protected override void Validate(List<OrbitalObject> objects)
    {
        base.Validate(objects);

        bool hasSatellite = objects.OfType<Satellite>().Any();
        bool hasDebris = objects.OfType<SpaceDebris>().Any();

        if (!hasSatellite)
            throw new OrbitalDataException("Pipeline: nenhum Satellite encontrado nos dados simulados.");
        if (!hasDebris)
            throw new OrbitalDataException("Pipeline: nenhum SpaceDebris encontrado nos dados simulados.");
    }
}
