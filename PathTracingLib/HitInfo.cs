namespace PathTracingLib;

public struct HitInfo
{
    public double T;
    public Vector3 HitPoint, Normal;
    public bool HasIntersection;
    public Material Material;
}