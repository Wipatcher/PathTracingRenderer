namespace PathTracingLib.Primitives;

public abstract class Primitive
{
    protected Vector3 position;
    protected Material material;

    protected Primitive(Vector3 position, Material material)
    {
        this.position = position;
        this.material = material;
    }
    
    public abstract HitInfo GetIntersections(Ray ray);
}