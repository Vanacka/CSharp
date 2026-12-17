namespace CSharp;

public class WordCountProcessor : ITokenProcessor
{
    private Dictionary<string, int> _wordCounts = new Dictionary<string, int>();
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
        var keys = _wordCounts.Keys.ToList();
        keys.Sort();
        foreach (var key in keys)
        {
            Console.WriteLine($"{key}: {_wordCounts[key]}");
        }
    }
}