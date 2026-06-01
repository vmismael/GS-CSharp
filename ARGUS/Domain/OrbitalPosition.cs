namespace ARGUS.Domain;

public struct OrbitalPosition
{
    public double X { get; init; }
    public double Y { get; init; }
    public double Z { get; init; }
    public DateTime Timestamp { get; init; }

    public OrbitalPosition(double x, double y, double z, DateTime timestamp)
    {
        X = x;
        Y = y;
        Z = z;
        Timestamp = timestamp;
    }

    public override string ToString() => $"Pos(X={X:F1}, Y={Y:F1}, Z={Z:F1})";
}
