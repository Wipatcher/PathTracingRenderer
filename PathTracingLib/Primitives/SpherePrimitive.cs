namespace PathTracingLib.Primitives;

public class SpherePrimitive : Primitive
{
    private double radius;
    
    public SpherePrimitive(Vector3 position, double radius, Material material) : base(position, material)
    {
        this.radius = radius;
    }
    
    public override HitInfo GetIntersections(Ray ray)
    {
        HitInfo hitInfo = new HitInfo();
        
        double k = Vector3.Dot(ray.Direction, ray.Origin - position);
        double c = Vector3.Dot(ray.Origin - position, ray.Origin - position) - radius * radius;

        double d = k * k - c;
        if (d >= 0)
        {
            double t = -k - Math.Sqrt(d);

            if (t >= 0)
            {
                hitInfo.T = t;
                hitInfo.HitPoint = ray.Origin + ray.Direction * (float)t;
                hitInfo.Normal = Vector3.Normalize(hitInfo.HitPoint - position);
                hitInfo.HasIntersection = true;
                hitInfo.Material = material;
            }
        }
        
        return hitInfo;
    }
}