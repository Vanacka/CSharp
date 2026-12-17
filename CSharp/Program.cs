using CSharp;
using CSharp.Huffman;

namespace CSharp;

class Program
{
    static void Main(string[] args)
    {
        var huffmanApp = new HuffannApp(Console.Out);
        huffmanApp.Run(args);
    }
}
