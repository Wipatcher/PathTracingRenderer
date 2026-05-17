using PathTracingLib;
using System.Drawing;
using System.Numerics;

namespace TestApp;

class Program
{
    static void Main(string[] args)
    {
        const int width = /*720*/1000, height = 480, samples = 5000, bounces = 10;
        
        Bitmap bitmap = new Bitmap(width, height);
        Camera camera = new Camera(new Vector3(0, 2.5f, 0), 90);
        
        Vector3[,] image = Renderer.RenderImage(camera, TestScenes.TestScene4, bitmap.Width, bitmap.Height, samples, bounces);
        for (int y = 0; y < height; y++)
        {
            for(int x = 0; x < width; x++)
            {
                bitmap.SetPixel(x, y, Color.FromArgb(255, (int)(image[y, x].X * 255), (int)(image[y, x].Y * 255), (int)(image[y, x].Z * 255)));
            }
        }

        bitmap.Save("..\\..\\..\\renders\\render.png");
    }
}