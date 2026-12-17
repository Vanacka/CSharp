namespace CSharp.Huffman;

public class Huffman
{
    private TextWriter _writer;
    private FileStream _reader;
    private int[] _byteFrequency =  new int[256];

    public Huffman(TextWriter writer,  FileStream reader)
    {
        _writer = writer;
        _reader = reader;
    }

    public void Run()
    {
        int currentByte = _reader.ReadByte();
        while (currentByte != -1)
        {
            _byteFrequency[currentByte]++;
            currentByte = _reader.ReadByte();
        }

        var huffmanProcessor = new HuffmanProcessor(_writer);
        var leafNodes = new List<INode>();
        for (int i = 0; i < _byteFrequency.Length; i++)
        {
            if (_byteFrequency[i] > 0)
            {
                leafNodes.Add(huffmanProcessor.CreateLeaf(i,  _byteFrequency[i]));
            }
        }

        if (leafNodes.Count > 0)
        {
            huffmanProcessor.Finish(leafNodes);
        }
    }
}