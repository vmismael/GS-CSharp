using ARGUS.Domain;

namespace ARGUS.Interfaces;

public interface ITrackable
{
    OrbitalPosition GetPosition();
    double GetVelocity();
    void UpdateTrajectory(OrbitalPosition newPosition);
}
