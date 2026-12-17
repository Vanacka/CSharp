namespace CSharp.MultiFileTextJustifier;

public class MultiFileTokenReader : ITokenReader
{
    private readonly string[] _inputFilesNames;
    private int _next = 0;
    private TokenReader? _currentFileTokenReader; 
    private TextReader? _reader;

    public MultiFileTokenReader(string[] inputFilesNames)
    {
        _inputFilesNames = inputFilesNames;
    }

    public Token ReadNextToken()
    {
        while (true)
        {
            if (_currentFileTokenReader == null)
            {
                if (_next >= _inputFilesNames.Length)
                    return new Token(TokenType.EndOfFile, "");

                _reader = TryOpen(_inputFilesNames[_next++]);
                if (_reader == null) continue;
                _currentFileTokenReader = new TokenReader(_reader);
            }
            
            Token token = _currentFileTokenReader.ReadNextToken();
            
            if (token.Type == TokenType.EndOfFile)
            {
                _reader!.Dispose();
                _reader = null;
                _currentFileTokenReader = null;
                continue;
            }
            return token;
        }
    }

    private static TextReader? TryOpen(string path)
    {
        try
        {
            return new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
        }
        catch(Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is ArgumentException ||
            ex is NotSupportedException
        )
        {
            return null;
        }
    }
}