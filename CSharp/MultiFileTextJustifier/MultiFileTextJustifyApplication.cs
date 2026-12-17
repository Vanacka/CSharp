namespace CSharp.MultiFileTextJustifier;

public class MultiFileTextJustifyApplication
{
    private readonly TextWriter _console;

    public MultiFileTextJustifyApplication(TextWriter console)
    {
        _console = console;
    }
    
    public void Run(string[] args)
    {
        bool highlight = false;
        if (args.Length > 0 && args[0] == "--highlight-spaces")
        {
            highlight = true;
        }

        int minimumArgs;
        if (highlight)
        {
            minimumArgs = 4;
        }
        else
        {
            minimumArgs = 3;
        }

        if (args.Length < minimumArgs)
        {
            _console.WriteLine("Argument Error");
            return;
        }

        int width;
        if (!int.TryParse(args[args.Length - 1], out width))
        {
            _console.WriteLine("Argument Error");
            return;
        }

        if (width < 0)
        {
            _console.WriteLine("Argument Error");
            return;
        }

        string output = args[args.Length - 2];

        int firstInputIndex;
        if (highlight)
        {
            firstInputIndex = 1;
        }
        else
        {
            firstInputIndex = 0;
        }

        int inputCount = args.Length - 2 - firstInputIndex;
        string[] inputs = new string[inputCount];
        for (int i = 0; i < inputCount; i++)
        {
            inputs[i] = args[firstInputIndex + i];
        }

        string newLine;
        char space;
        if (highlight)
        {
            newLine = "<-\n";
            space = '.';
        }
        else
        {
            newLine = "\n";
            space = ' ';
        }

        try
        {
            using TextWriter writer = File.CreateText(output);

            ITokenReader reader = new ParagraphDetectingTokenReaderDecorator(new MultiFileTokenReader(inputs));
            ITokenProcessor processor = new TextJustifierProcessor(writer, width)
            {
                NewLineCharacter = newLine,
                SpaceCharacter = space
            };

            bool hasWord = false;
            while (true)
            {
                Token token = reader.ReadNextToken();
                if (token.Type == TokenType.EndOfFile) break;
                if (token.Type == TokenType.Word) hasWord = true;
                processor.ProcessToken(token);
            }
            processor.Finish();

            if (!hasWord) writer.Write(newLine);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                   ex is ArgumentException || ex is NotSupportedException)
        {
            _console.WriteLine("File Error");
        }
    }
}