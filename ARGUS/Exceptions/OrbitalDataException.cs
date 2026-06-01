namespace ARGUS.Exceptions;

public class OrbitalDataException : Exception
{
    public OrbitalDataException(string message) : base(message) { }

    public OrbitalDataException(string message, Exception inner) : base(message, inner) { }
}
