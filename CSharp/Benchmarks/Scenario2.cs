using System.Text;
using BenchmarkDotNet.Attributes;

namespace CSharp.Benchmarks;

public class Scenario2
{
    private string _text = "";
    private TextReader _reader;
    
    public int VocabularySize = 10_000;

    [GlobalSetup]
    public void GlobalSetup()
    {
        var rnd = new Random(67);
        var sb = new StringBuilder();

        for (int i = 0; i < 100_000; i++)
        {
            int id = rnd.Next(VocabularySize);
            sb.Append("word");
            sb.Append(id);
            sb.Append(' ');
        }

        _text = sb.ToString();
    }

    [IterationSetup]
    public void Setup()
    {
        _reader = new StringReader(_text);
    }
    /*public WordCounter(TextReader reader)
    {
        _reader = reader;
    }

    [IterationSetup]
    public void Setup()
    {
        _reader = new StringReader("""
                                   Vstup je jedna věta, tedy asi 14 slov a 10 unikátních. Pro takhle malé N rozhoduje konstantní režie, ne O(N log N). Dictionary ve Finish() volá OrderBy, což alokuje buffer a iterátory, vytvoří delegáta a comparer. SortedDictionary a SortedList už jsou seřazené, takže Finish() jen projde kolekci. Ta konstantní režie je celý rozdíl.
                                   Reader z [GlobalSetup] se vyčerpá. První iterace přečte větu, všechny další čtou prázdný vstup. Benchmark pak měří skoro jen Finish() nad prázdnou kolekcí, a tam má OrderBy režii a ostatní nic.
                                   OrderBy(x => x.Key) bez comparera používá kulturní porovnávání stringů. To je řádově pomalejší než StringComparer.Ordinal. Pozor, SortedDictionary a SortedList bez comparera ho používají taky, při každém vložení. U Dictionary ho ale můžeš ušetřit až na konci, a právě tam ti to teď škodí nejvíc.
                                   Píšeš do Console.WriteLine. Výstup je u všech variant stejný, ale je to zbytečný šum.
                                   """);
    }*/
    
    [Benchmark]
    public void RunBenchmarkDictionary()
    {
        ITokenReader tokenReader = new TokenReader(_reader);
        ITokenProcessor processor = new WordCountProcessor(new Dictionary<string, int>(), false);
        while (true)
        {
            Token token = tokenReader.ReadNextToken();
            if (token.Type == TokenType.EndOfFile)
            {
                break;
            }
            processor.ProcessToken(token);
        }
        processor.Finish();
    }
    
    [Benchmark]
    public void RunBenchmarkSortedDictionary()
    {
        ITokenReader tokenReader = new TokenReader(_reader);
        ITokenProcessor processor = new WordCountProcessor(new SortedDictionary<string, int>(), true);
        while (true)
        {
            Token token = tokenReader.ReadNextToken();
            if (token.Type == TokenType.EndOfFile)
            {
                break;
            }
            processor.ProcessToken(token);
        }
        processor.Finish();
    }
    
    [Benchmark]
    public void RunBenchmarkSortedList()
    {
        ITokenReader tokenReader = new TokenReader(_reader);
        ITokenProcessor processor = new WordCountProcessor(new SortedList<string, int>(), true);
        while (true)
        {
            Token token = tokenReader.ReadNextToken();
            if (token.Type == TokenType.EndOfFile)
            {
                break;
            }
            processor.ProcessToken(token);
        }
        processor.Finish();
    }
}