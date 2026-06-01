# ARGUS — Adaptive Risk and Guidance for Unified Surveillance

Sistema de monitoramento de detritos espaciais desenvolvido em C# .NET 8 para a Global Solution da FIAP.

---

## Integrantes

| Nome | RM |
|---|---|
| Danilo Gronski Wendler | 556602 |
| Júlio César Ruiz Zequin | 554676 |
| Italo Caliari Silva | 554758 |
| Pedro Henrique Muzel Santos | 555983 |
| Vitor Montemor Ismael | 556027 |

---

## Motivacao

Atualmente mais de 30.000 fragmentos de detritos espaciais orbitam a Terra na Low Earth Orbit (LEO, abaixo de 2.000 km). Esses objetos — fragmentos de foguetes, satelites inativos e residuos de colisoes anteriores — se movem a velocidades de ate 7,8 km/s e representam risco direto para satelites operacionais que sustentam GPS, telecomunicacoes, previsao meteorologica e monitoramento climatico.

O ARGUS monitora riscos de colisao em tempo real, calcula manobras de desvio autonomas e registra historico de alertas, permitindo que operadores de frotas espaciais respondam rapidamente a situacoes criticas.

---

## Alinhamento ODS

| ODS | Conexao |
|-----|---------|
| **ODS 9 — Industria, Inovacao e Infraestrutura** | Protecao da infraestrutura espacial que sustenta comunicacoes globais, GPS e monitoramento ambiental. O ARGUS viabiliza operacoes continuas de satelites criticos. |
| **ODS 11 — Cidades e Comunidades Sustentaveis** | Continuidade dos servicos de monitoramento ambiental e alertas climaticos que dependem de satelites na LEO, essenciais para gestao de riscos urbanos. |

---

## Como executar

### Pre-requisitos

- .NET 8 SDK — [download](https://aka.ms/dotnet/download)

### Comandos

```bash
# Clonar / entrar na pasta
cd "Projects/C# GS/ARGUS"

# Compilar
dotnet build

# Executar
dotnet run
```

---

## Arquitetura

O projeto e organizado em quatro camadas principais:

### Domain
Entidades centrais do sistema:
- `OrbitalObject` — classe abstrata base com propriedades de ID, nome, posicao e velocidade. Contem `OrbitalConstants` como inner class estatica.
- `Satellite` — partial class que herda `OrbitalObject` e implementa `ITrackable`. Dividida em `Satellite.Core.cs` (propriedades e ITrackable) e `Satellite.Maneuver.cs` (logica de manobra).
- `SpaceDebris` — detrito espacial com tamanho, origem e nivel de risco.
- `OrbitalPosition` — struct value type com coordenadas X, Y, Z em km e timestamp.
- `RiskLevel` — enum: Unknown, Safe, Warning, Critical.
- `Alert` — classe abstrata com tres subclasses: `ProximityAlert`, `CriticalAlert`, `ManeuverAlert`.

### Interfaces
Contratos que desacoplam as camadas:
- `ITrackable` — GetPosition(), GetVelocity(), UpdateTrajectory()
- `IRiskAssessable` — CalculateRisk(), GetRiskLevel()

### Services
Logica de negocio:
- `RiskEngine` — calcula distancia euclidiana 3D entre objetos e emite alertas conforme limiar (<1 km = Critical, <5 km = Warning). Implementa `IRiskAssessable`. Mantem historico filtravel por intervalo de tempo.
- `AlertService` — orquestra o processamento de alertas com injecao de `IRiskAssessable`. Imprime alertas no console e gera sumario por nivel de risco.
- `ManeuverPlanner` — calcula vetor de evasao (+5 km em X e Y) e aciona `satellite.ExecuteManeuver()` com tratamento de excecao.

### Pipeline
Ingestao de dados com Template Method pattern:
- `DataPipeline` — classe abstrata com metodo `Run()` nao-virtual que encadeia Fetch → Parse → Validate → Store com tratamento de erro.
- `SimulatedPipeline` — implementacao com dados hardcoded: 3 satelites e 4 detritos com posicoes propositalmente proximas para acionar alertas reais.

---

## Diagrama de fluxo

```
SimulatedPipeline
      |
      v
   Run(): Fetch() -> Parse() -> Validate() -> Store()
      |
      v
  LoadedObjects (List<OrbitalObject>)
      |
      +-- satellites (OfType<Satellite>)
      +-- debrisList (OfType<SpaceDebris>)
      |
      v
  RiskEngine.Evaluate(satellite, debris)
      |
      +-- distancia < 1.0 km  --> CriticalAlert
      +-- distancia < 5.0 km  --> ProximityAlert
      +-- distancia >= 5.0 km --> Safe (null)
      |
      v
  AlertService.Process()
      |
      +--> Console output com timestamp
      +--> _emittedAlerts[]
      |
      v (se CriticalAlert)
  ManeuverPlanner.PlanAndExecute()
      |
      +--> CalculateEvasionVector() (+5 km X, +5 km Y)
      +--> satellite.ExecuteManeuver(newPosition)
      +--> ManeuverAlert --> Console output
      |
      v
  RiskEngine.GetHistoryInRange()
      |
      v
  AlertService.PrintSummary()
      |
      v
  "Monitoramento concluido. Frota segura."
```

---

## Criterios atendidos

| Criterio FIAP | Implementacao |
|---|---|
| Heranca e polimorfismo | `OrbitalObject` abstrata → `Satellite`, `SpaceDebris`; `Alert` abstrata → `ProximityAlert`, `CriticalAlert`, `ManeuverAlert` |
| Interface | `ITrackable` (Domain/Satellite, SpaceDebris), `IRiskAssessable` (Services/RiskEngine) |
| Partial class | `Satellite` dividida em `Satellite.Core.cs` e `Satellite.Maneuver.cs` |
| Struct (value type) | `OrbitalPosition` |
| Enum | `RiskLevel` |
| Classe abstrata | `OrbitalObject`, `Alert`, `DataPipeline` |
| Inner class estatica | `OrbitalObject.OrbitalConstants` |
| Excecao customizada | `OrbitalDataException : Exception` |
| LINQ | `OfType<T>()`, `GroupBy()`, `Where()`, `Any()`, `OrderByDescending()` |
| Design Pattern | Template Method em `DataPipeline` |
| Injecao de dependencia | `AlertService(IRiskAssessable)` |
| Tratamento de excecoes | try/catch em `DataPipeline.Run()`, `ManeuverPlanner.PlanAndExecute()` |
| Historico temporal | `RiskEngine.GetHistoryInRange(from, to)` |
