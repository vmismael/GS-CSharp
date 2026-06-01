using ARGUS.Domain;
using ARGUS.Exceptions;

namespace ARGUS.Pipeline;

public abstract class DataPipeline
{
    private List<OrbitalObject> _loadedObjects = new();

    public IReadOnlyList<OrbitalObject> LoadedObjects => _loadedObjects.AsReadOnly();

    public void Run()
    {
        try
        {
            var raw = Fetch();
            var parsed = Parse(raw);
            Validate(parsed);
            Store(parsed);
        }
        catch (OrbitalDataException ex)
        {
            Console.WriteLine($"[Pipeline] Erro orbital: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Pipeline] Erro inesperado: {ex.Message}");
        }
    }

    protected abstract List<OrbitalObject> Fetch();
    protected abstract List<OrbitalObject> Parse(List<OrbitalObject> raw);

    protected virtual void Validate(List<OrbitalObject> objects)
    {
        if (objects.Count == 0)
            throw new OrbitalDataException("Pipeline: lista de objetos orbitais vazia apos parsing.");
    }

    protected virtual void Store(List<OrbitalObject> objects)
    {
        _loadedObjects = objects;
        Console.WriteLine($"Pipeline: {objects.Count} objetos carregados com sucesso.");
    }
}
