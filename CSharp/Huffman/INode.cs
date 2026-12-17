using System.Text;

namespace CSharp.Huffman;

abstract class Node
{
    public int Weight { get; init; }
    public abstract void Print(StringBuilder builder);
}

public class Leaf : Node
{
    
}

public class 