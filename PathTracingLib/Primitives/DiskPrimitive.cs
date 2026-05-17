namespace PathTracingLib.Primitives;

public class DiskPrimitive : Primitive
{
    private Vector3 normal;
    private double radius;
    
    public DiskPrimitive(Vector3 position, Vector3 normal, double radius, Material material) : base(position, material)
    {
        this.normal = normal;
        this.radius = radius;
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
                Vector3 hitPoint = ray.Origin + ray.Direction * (float)t;
                if ((hitPoint - position).Length() > radius) return hitInfo;
                
                hitInfo.T = t;
                hitInfo.HitPoint = hitPoint;
                hitInfo.Normal = normal;
                hitInfo.HasIntersection = true;
                hitInfo.Material = material;
            }
        }

        return hitInfo;
    }
}