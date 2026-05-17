namespace PathTracingLib;

public struct Ray
{
    public Vector3 Origin, Direction;
    
    public Ray(Vector3 origin, Vector3 direction)
    {
        Origin = origin;
        Direction = direction;
    }
}