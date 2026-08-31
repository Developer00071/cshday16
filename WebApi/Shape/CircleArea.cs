namespace WebApi.Shape;

public static class CircleArea<T>
{
    static List<T> values = new List<T>();

    public static void voidClacCircleArea(double radius)
    {
        System.Console.WriteLine(3.14 * radius * radius);
    }
    public static void ClacCircleArea(double radius)
    {
        System.Console.WriteLine(2 * 3.14 * radius);
    }
}

