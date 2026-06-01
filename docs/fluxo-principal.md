# Fluxo Principal — ARGUS

Diagrama detalhado do fluxo de dados desde a ingestao ate a emissao de alertas e execucao de manobras.

---

## Visao geral

```
Program.cs
├── [1] Banner ASCII
├── [2] SimulatedPipeline.Run()
│       ├── Fetch()        → List<OrbitalObject> (3 Satellites + 4 SpaceDebris)
│       ├── Parse()        → List<OrbitalObject> (pass-through)
│       ├── Validate()     → verifica !empty, tem Satellite, tem SpaceDebris
│       └── Store()        → _loadedObjects; imprime contagem
│
├── [3] Inventario
│       └── foreach OrbitalObject → GetStatus() + Describe()
│
├── [4] Avaliacao de Risco
│       ├── new RiskEngine()
│       ├── new AlertService(riskEngine)
│       └── foreach Satellite × SpaceDebris
│               └── AlertService.Process(sat, deb)
│                       ├── riskEngine.CalculateRisk(sat)  [IRiskAssessable]
│                       ├── (cast) riskEngine.Evaluate(sat, deb)
│                       │       ├── CalculateDistance(sat.GetPosition(), deb.GetPosition())
│                       │       │       └── sqrt((dx²+dy²+dz²))
│                       │       ├── dist < 1.0 km  → new CriticalAlert(id, satId, debId, dist)
│                       │       │                    _currentRisk = Critical
│                       │       ├── dist < 5.0 km  → new ProximityAlert(id, satId, debId)
│                       │       │                    _currentRisk = Warning
│                       │       └── dist >= 5.0 km → null; _currentRisk = Safe
│                       └── alert != null → _emittedAlerts.Add(); Console.WriteLine()
│
├── [5] Manobras de Desvio
│       └── foreach CriticalAlert
│               └── ManeuverPlanner.PlanAndExecute(sat, deb)
│                       ├── sat.CanManeuver()? (fuel>0 && !IsManeuverActive)
│                       ├── CalculateEvasionVector()
│                       │       └── new OrbitalPosition(X+5, Y+5, Z, now)
│                       ├── sat.ExecuteManeuver(newPosition)
│                       │       ├── IsManeuverActive = true
│                       │       ├── UpdateTrajectory(newPosition)
│                       │       └── FuelRemainingKg -= 12.5
│                       └── new ManeuverAlert(vector) → Console.WriteLine()
│
├── [6] Historico Temporal
│       └── riskEngine.GetHistoryInRange(now-60min, now)
│               └── LINQ Where(OccurredAt in range) → foreach → Console
│
└── [7] Sumario Final
        ├── alertService.PrintSummary()
        │       └── LINQ GroupBy(Level) → foreach grupo → Console
        └── "Monitoramento concluido. Frota segura."
```

---

## Posicoes simuladas e alertas esperados

| Satelite | Posicao (km) | Detrito | Posicao (km) | Distancia | Alerta |
|---|---|---|---|---|---|
| ISS-SIM | (0, 0, 0) | DEBRIS-D001 | (0.5, 0.3, 0.2) | ~0.62 km | **CriticalAlert** |
| STARLINK-001 | (10, 10, 10) | DEBRIS-D002 | (10, 13, 10) | 3.0 km | **ProximityAlert** |
| ARGUS-SAT-01 | (100, 200, 50) | todos detritos | > 300 km | >> 5 km | Safe (sem alerta) |

---

## Heranca das entidades de dominio

```
OrbitalObject (abstract)
├── Satellite (partial)
│   ├── Satellite.Core.cs  → ITrackable, construtor, Describe()
│   └── Satellite.Maneuver.cs → CanManeuver(), ExecuteManeuver()
└── SpaceDebris → ITrackable, Describe()

Alert (abstract)
├── ProximityAlert  → Level = Warning
├── CriticalAlert   → Level = Critical, DistanceKm
└── ManeuverAlert   → Level = Warning, ManeuverVector

DataPipeline (abstract) — Template Method
└── SimulatedPipeline → Fetch(), Parse(), Validate()
```

---

## Fluxo de excecoes

```
OrbitalDataException (custom)
  ├── lancada em RiskEngine.Evaluate() se satellite ou debris == null
  ├── lancada em DataPipeline.Validate() se lista vazia
  ├── lancada em SimulatedPipeline.Validate() se sem Satellite ou SpaceDebris
  └── capturada em DataPipeline.Run() (sem crash)

InvalidOperationException
  ├── lancada em Satellite.ExecuteManeuver() se !CanManeuver()
  └── capturada em ManeuverPlanner.PlanAndExecute() (sem crash)
```
