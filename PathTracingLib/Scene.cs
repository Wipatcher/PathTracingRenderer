using PathTracingLib.Primitives;

namespace PathTracingLib;

public sealed class Scene
{
    public Sky Sky { get; } = new Sky();

    private List<Primitive> primitives = new List<Primitive>();

    public void AddObject(Primitive primitive)
    {
        primitives.Add(primitive);
    }

    public HitInfo GetHitInfo(Ray ray)
    {
        HitInfo hitInfo = new HitInfo();
        hitInfo.T = float.MaxValue;
        
        foreach (var primitive in primitives)
        {
            HitInfo objHitInfo = primitive.GetIntersections(ray);

            if (!objHitInfo.HasIntersection) continue;
            if (objHitInfo.T <= hitInfo.T) hitInfo = objHitInfo;
        }

        return hitInfo;
    }
}