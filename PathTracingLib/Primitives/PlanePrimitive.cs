namespace PathTracingLib.Primitives;

public class PlanePrimitive : Primitive
{
    private Vector3 normal;
    
    public PlanePrimitive(Vector3 position, Vector3 normal, Material material) : base(position, material)
    {
        this.normal = normal;
    }

    public override HitInfo GetIntersections(Ray ray)
    {
        HitInfo hitInfo = new HitInfo();

        double k = Vector3.Dot(ray.Direction, normal);
        if (k < 0)
        {
            double t = Vector3.Dot(normal, position - ray.Origin) / k;

            if (t >= 0)
            {
                hitInfo.T = t;
                hitInfo.HitPoint = ray.Origin + ray.Direction * (float)t;
                hitInfo.Normal = normal;
                hitInfo.HasIntersection = true;
                hitInfo.Material = material;
            }
        }

        return hitInfo;
    }
}