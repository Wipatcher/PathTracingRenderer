namespace PathTracingLib.Primitives;

public class BoxPrimitive : Primitive
{
    private Vector3 point1, point2;
    
    public BoxPrimitive(Vector3 position, double size, Material material) : base(position, material)
    {
        this.point1 = new Vector3((float)-size);
        this.point2 = new Vector3((float)size);
    }

    public override HitInfo GetIntersections(Ray ray)
    {
        HitInfo hitInfo = new HitInfo();
        
        Vector3 closest = Vector3.Min((point1 + position - ray.Origin) / ray.Direction, (point2 + position - ray.Origin) / ray.Direction);
        Vector3 farthest = Vector3.Max((point1 + position - ray.Origin) / ray.Direction, (point2 + position - ray.Origin) / ray.Direction);

        double minT = Math.Max(Math.Max(closest.X, closest.Y), closest.Z);
        double maxT = Math.Min(Math.Min(farthest.X, farthest.Y), farthest.Z);

        if (minT > 0 && minT < maxT)
        {
            hitInfo.T = minT;
            hitInfo.HitPoint = ray.Origin + ray.Direction * (float)minT;

            Vector3 localHitPosition = hitInfo.HitPoint - position;
            if (Math.Abs(localHitPosition.X) > Math.Abs(localHitPosition.Y) && Math.Abs(localHitPosition.X) > Math.Abs(localHitPosition.Z))
            {
                hitInfo.Normal = Vector3.Normalize(new Vector3(localHitPosition.X, 0, 0));
                
            } 
            else if(Math.Abs(localHitPosition.Y) > Math.Abs(localHitPosition.Z))
            {
                hitInfo.Normal = Vector3.Normalize(new Vector3(0, localHitPosition.Y, 0));
            }
            else
            {
                hitInfo.Normal = Vector3.Normalize(new Vector3(0, 0, localHitPosition.Z));
            }

            hitInfo.HasIntersection = true;
            hitInfo.Material = material;
        }
        
        return hitInfo;
    }
}