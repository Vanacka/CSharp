using System.Text;

namespace CSharp;

public enum TokenType
{
    Word,
    EndOfFile,
    WhiteSpace,
    NewLine,
    EndOfParagraph,
    Empty
}

public interface ITokenReader
{
    Token ReadNextToken();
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

public class ParagraphDetectingTokenReaderDecorator : ITokenReader
{
    private ITokenReader _reader;
    private int _newLineCount;
    private bool _isThereWord;
    private Token? _pendingWord;
    
        
    public ParagraphDetectingTokenReaderDecorator (ITokenReader reader)
    {
        _newLineCount = 0;
        _reader = reader;
        _isThereWord = false;
        _pendingWord = null;
    }

    public Token ReadNextToken()
    {
        // Returns Word that indicated Paragraph end
        if (_pendingWord != null)
        {
            Token pendingWord = (Token)_pendingWord;
            _pendingWord = null;
            return pendingWord;
        }
        while (true)
        {
            Token token = _reader.ReadNextToken();

            switch (token.Type)
            {
                // Ignore WhiteSpaces
                case TokenType.WhiteSpace:
                    break;
                // Count NewLines
                case TokenType.NewLine:
                    _newLineCount++;
                    break;
                // Returns Word and decides if there is new Paragraph
                case TokenType.Word:
                    bool isParagraph = _isThereWord && (_newLineCount >= 2);
                    _newLineCount = 0;
                    _isThereWord = true;
                    // If there was >= 2 NewLines, then this Word is the beginning of new Paragraph
                    if (isParagraph)
                    {
                        _pendingWord = token;
                        return new Token(TokenType.EndOfParagraph, "");
                    }
                    return token;
                // Returns EndOfFile no new Paragraph can begin after
                case TokenType.EndOfFile:
                    if (_isThereWord)
                    {
                        _isThereWord = false;
                        _pendingWord = token;
                        return new Token(TokenType.EndOfParagraph, "");
                    }
                    return token;
            }
        }
    }
}