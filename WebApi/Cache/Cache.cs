namespace WebApi.Cache;

public static class Cache<T>
{
    static List<T> items = new List<T>();
     public static void Add(T item)
    {
         items.Add(item);
    }
    public static List<T> Get()
    {
        return items;
    }
    public static void Remove(T id)
    {
     items.Remove(id);
    }
}
                      
