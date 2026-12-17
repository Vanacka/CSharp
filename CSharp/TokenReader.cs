using System.Text;

namespace CSharp;

public enum TokenType
{
    Word,
    EndOfFile,
    WhiteSpace,
    NewLine,
    Empty
}


public interface ITokenReader
{
    public Token ReadNextToken();
}
public readonly struct Token
{
    public TokenType Type { get; }
    public string Value { get; }
    
    public Token (TokenType type, string value)
    {
        Type = type;
        Value = value;
    }
}

public class TokenReader : ITokenReader
{
    private TextReader _reader;
    private char[] _whiteSpaces = new[] { ' ', '\t' };
    private StringBuilder _currentWord = new StringBuilder();

    public TokenReader(TextReader reader)
    {
        _reader = reader;
    }

    private bool IsWhitespace(char chr)
    {
        foreach (var whiteSpace in _whiteSpaces)
        {
            if (chr == whiteSpace)
            {
                return true;
            }
        }
        return false;
    }

    private Token CreateWord()
    {
        string word = _currentWord.ToString();
        _currentWord.Clear();
        return new Token(TokenType.Word, word);
    }
    
    public Token ReadNextToken()
    {
        while (true)
        {
            int next = _reader.Peek();
            if (next == -1)
            {
                if (_currentWord.Length > 0)
                {
                    return CreateWord();
                }
                return new Token(TokenType.EndOfFile, "");
            }
            char chr = (char)next;
            if (IsWhitespace(chr))
            {
                if (_currentWord.Length > 0)
                {
                    return CreateWord();
                }
                _reader.Read();
                return new Token(TokenType.WhiteSpace, "");
            }

            if (chr == '\n')
            {
                if (_currentWord.Length > 0)
                {
                    return CreateWord();
                }
                _reader.Read();
                return new Token(TokenType.NewLine, "");
            }
            _currentWord.Append(chr);
            _reader.Read();
        }
    }
}