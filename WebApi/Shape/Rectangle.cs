namespace WebApi.Cache;

public static class Rectangle<T>
{
    static List<T> values = new List<T>();
      public static void ClacRecteArea(double radius, double with)
    {
        System.Console.WriteLine(radius * with);
    }
    public static void CalcRectPeroimetr(double radius, double with)
    {
        System.Console.WriteLine(radius * with);
    }
}
