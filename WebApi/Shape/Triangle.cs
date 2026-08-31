namespace WebApi.Shape;

public class Triangle<T>
{
     static List<T> values = new List<T>();
   public static void CalcTriangle(double basee, double height)
    {
        System.Console.WriteLine(0.5 * basee * height);
    }
    public static void CalcTrianglePerimetr(double s1, double s2, double s3)
    {
        System.Console.WriteLine(s1 + s2 + s3);
    }
}

