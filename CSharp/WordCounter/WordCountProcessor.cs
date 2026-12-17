namespace CSharp;

public class WordCountProcessor : ITokenProcessor
{
    private IDictionary<string, int> _wordCounts;
    private bool _sort;

    public WordCountProcessor(IDictionary<string, int> wordCounts, bool sort)
    {
        _wordCounts = wordCounts;
        _sort = sort;
    }
    public void ProcessToken(Token token)
    {
        if (token.Type == TokenType.Word)
        {
            if (!_wordCounts.ContainsKey(token.Value))
            {
                _wordCounts.Add(token.Value, 1);
            }
            else
            {
                _wordCounts[token.Value]++;
            }
        }
    }

    public void Finish()
    {
        if (!_sort)
        {
            foreach (KeyValuePair<string, int> pair in _wordCounts.OrderBy(x => x.Key))
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
        }
        else
        {
            foreach (var pair in _wordCounts)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
        }
    }
}