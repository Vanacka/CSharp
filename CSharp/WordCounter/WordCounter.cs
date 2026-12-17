namespace CSharp;

public class WordCounter
{
    private TextReader _reader;
    private IDictionary<string, int> _dictionary;
    
    public WordCounter(TextReader reader)
    {
        _reader = reader;
    }

    public void Run()
    {
        ITokenReader tokenReader = new TokenReader(_reader);
        ITokenProcessor processor = new WordCountProcessor(_dictionary, false);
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