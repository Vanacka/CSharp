namespace CSharp;
using System.IO;

public class TextJustifier
{
    private TextReader _reader;
    private TextWriter _writer;
    private readonly int _rowWidth;
    
    public TextJustifier(TextReader reader, TextWriter writer, int rowWidth)
    {
        _reader = reader;
        _writer = writer;
        _rowWidth = rowWidth;
        
    }

    public void Run()
    {
        ITokenReader tokenReader = new ParagraphDetectingTokenReaderDecorator(new TokenReader(_reader));
        ITokenProcessor processor = new TextJustifierProcessor(_writer, _rowWidth);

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