namespace CSharp;

public class WordCountApp
{
    private TextWriter _console;
    
    public  WordCountApp(TextWriter console)
    {
        _console = console;
    }

    public void Run(string[] args)
    {
        if (args.Length != 1)
        {
            _console.WriteLine("Argument Error");
            return;
        }
        
        string input = args[0];


        try
        {
            using TextReader reader = File.OpenText(input);
            //WordCounter wordCounter = new WordCounter(reader);
            //wordCounter.RunBenchmarkDictionary();
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is ArgumentException ||
            ex is NotSupportedException
        )
        {
            _console.WriteLine("File Error");
            return;
        }
    }
}