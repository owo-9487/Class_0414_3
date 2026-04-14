namespace Class_0414_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Caller c = new Caller();
            c.Call(new Person());
            c.Call(new Student());
            c.Call(new Teacher());
        }
    }
}
