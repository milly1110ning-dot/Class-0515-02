using System.ComponentModel.Design.Serialization;

namespace Class_0515_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IName p1 = new Person();
            p1.GetName();

            Console.WriteLine(p1.GetName());
        }
    }
}
