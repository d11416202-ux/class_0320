using System.Runtime.InteropServices.JavaScript;

namespace class_0320_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Test joe = new Test();
           Test mary = new Test();

            Test tom;

            //joe.Mid = 80;
            //joe.Final = 76;

            joe.SetGrace(80, 76);

            tom = joe;

            //mary.Mid = 65;
            //mary.Final = 80;

            //console.WriteLine("Joe " + joe.Mid);
            //console.WriteLine("Joe " + joe.Final);
            Console.WriteLine("Joe " + joe.GetAvg(). ToString());

            //console.WriteLine("Mary " + mary.Mid);
            //console.WriteLine("Mary " + mary.Final);

            //joe .Mid = 59;
            //joe .Final = 40;

            //console.WriteLine("Joe " + joe.Mid);
            //console.WriteLine("Joe " + joe.Final);

        }
    }
}
