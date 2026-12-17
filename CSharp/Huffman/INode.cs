using System.Text;

namespace CSharp.Huffman;

public interface INode
{
    long Weight { get; init; }
    string Print();
}

public class Leaf : INode
{
    public long Weight { get; init; }
    public int Symbol { get; init; }

    public Leaf(long weight, int symbol)
    {
        Weight = weight;
        Symbol = symbol;
    }

    public string Print()
    {
        return $"*{Symbol}:{Weight}";
    }
}

public class InternalNode : INode
{
    public INode Left { get; init; }
    public INode Right { get; init; } 
    public long Weight { get; init; }
    public int Time { get; init; }

    public InternalNode(INode left, INode right, int time)
    {
        Left = left;
        Right = right;
        Time = time;
        Weight = left.Weight + right.Weight;
    }

    public string Print()
    {
        return $"{Weight} {Left.Print()} {Right.Print()}";
    }
}

public static class NodeComparer
{
    private static int CompareNodes(INode a, INode b)
    {
        if (a.Weight != b.Weight)
        {
            if (a.Weight > b.Weight)
            {
                return 1;
            }
            return -1;
        }
        bool isALeaf = a is Leaf;
        bool isBLeaf =  b is Leaf;

        if (isALeaf && !isBLeaf)
        {
            return -1;
        }

        if (!isALeaf && isBLeaf)
        {
            return 1;
        }

        if (isALeaf && isBLeaf)
        {
            Leaf leafA = (Leaf)a;
            Leaf leafB = (Leaf)b;

            if (leafA.Symbol > leafB.Symbol)
            {
                return 1;
            }
            return -1;
        }

        InternalNode nodeA = (InternalNode)a;
        InternalNode nodeB = (InternalNode)b;
        if (nodeA.Time > nodeB.Time)
        {
            return 1;
        }
        return -1;
    }

    public static List<INode> SortNodes(List<INode> nodes)
    {
        nodes.Sort(CompareNodes);
        return nodes;
    }
}
