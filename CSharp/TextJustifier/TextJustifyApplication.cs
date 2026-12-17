namespace CSharp;
using System;

public class TextJustifyApplication
{
    private TextWriter _console;
    
    public  TextJustifyApplication(TextWriter console)
    {
        _console = console;
    }

    public void Run(string[] args)
    {
        if (args.Length != 3)
        {
            _console.WriteLine("Argument Error");
            return;
        }
        if (!int.TryParse(args[2], out int rowWidth))
        {
            _console.WriteLine("Argument Error");
            return;
        }

        if (rowWidth < 0)
        {
            _console.WriteLine("Argument Error");
            return;
        }
        
        string input = args[0];
        string output = args[1];

        try
        {
            using TextReader reader = File.OpenText(input);
            using TextWriter writer = File.CreateText(output);
            TextJustifier textJustifier = new TextJustifier(reader, writer, rowWidth);
            textJustifier.Run();
        }
        /*
         * https://claude.ai/share/31be1883-ad48-4d41-bbc3-288d95ce2d26
         */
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