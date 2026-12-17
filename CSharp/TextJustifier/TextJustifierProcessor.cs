namespace CSharp;

public class TextJustifierProcessor : ITokenProcessor
{
    private int _rowWidth;
    private TextWriter _writer;
    private Queue<string> _line = new Queue<string>();
    private int _letterCount;

    public TextJustifierProcessor(TextWriter writer, int rowWidth)
    {
        _writer = writer;
        _rowWidth = rowWidth;
    }
    
    public void ProcessToken(Token token)
    {
        switch (token.Type)
        {
            case TokenType.Word:
                AddWordToLine(token.Value);
                break;
            case TokenType.EndOfParagraph:
                WriteLastLine();
                _writer.Write('\n');
                break;
        }
    }

    public void Finish()
    {
        WriteLastLine();
    }
    private void AddWordToLine(string word)
    {
        int spaceCount = _line.Count;
        if (_line.Count > 0 && _letterCount + spaceCount + word.Length > _rowWidth)
        {
            WriteLine();
        }
        _line.Enqueue(word);
        _letterCount += word.Length;
    }
    
    private void WriteLine()
    {
        int gaps = _line.Count - 1;
        if (gaps == 0)
        {
            _writer.Write(_line.Dequeue());
        }
        else
        {
            int spaces = _rowWidth - _letterCount;
            int basicGap = spaces / gaps;
            int extraSpaces = spaces % gaps;
            int gapIndex = 0;
            while (_line.Count > 0)
            {
                _writer.Write(_line.Dequeue());
                if (_line.Count > 0)
                {
                    int currentGap = basicGap;
                    if (gapIndex < extraSpaces)
                    {
                        currentGap++;
                    }
                    _writer.Write(new string(' ', currentGap));
                    gapIndex++;
                }
            }
        }
        _writer.Write('\n');
        _letterCount = 0;
    }
    
    private void WriteLastLine()
    {
        if (_line.Count == 0) return;

        bool firstWordOnLine = true;
        while (_line.Count > 0)
        {
            if (!firstWordOnLine) _writer.Write(' ');
            _writer.Write(_line.Dequeue());
            firstWordOnLine = false;
        }
        _writer.Write('\n');
        _letterCount = 0;
    }
}