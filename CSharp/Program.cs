using CSharp;
using NezarkaBookstore;

namespace CSharp;

class Program
{
    static void Main(string[] args)
    {
        var nezarkaApplication = new NezarkaApplication(Console.In, Console.Out);
        nezarkaApplication.Run();
    }
}
