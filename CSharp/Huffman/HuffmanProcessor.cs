namespace CSharp.Huffman;

public class HuffmanProcessor
{
    private TextWriter _writer;

    public HuffmanProcessor(TextWriter writer)
    {
        _writer = writer;
    }
    
    public INode CreateLeaf(int value, int frequency)
    {
        return new Leaf(frequency, value);
    }

    public void Finish(List<INode> nodes)
    {
        int time = 0;
        while (nodes.Count > 1)
        {
            NodeComparer.SortNodes(nodes);
            INode left = nodes[0];
            INode right = nodes[1];
            nodes.RemoveRange(0,2);
            nodes.Add(new InternalNode(left, right, time));
            time++;
        }
        var root = nodes[0];
        _writer.Write(root.Print());
    }
}