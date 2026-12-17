namespace CSharp.Huffman;

public class HuffannApp
{
    
        private TextWriter _console;
    
        public  HuffannApp(TextWriter console)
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

            FileStream reader;
            
            try
            {
                reader = File.OpenRead(input);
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

            using (reader)
            {
                Huffman huffman = new Huffman(_console, reader);
                huffman.Run();
            }
        }
}