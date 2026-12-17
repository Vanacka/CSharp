namespace CSharp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            (string fileName, string outputFileName, int rowWidth) = ArgumentExtractor.GetOnlyThreeArg(args);
            using ITextReader tr = new FileReader(fileName);
            using ITextWriter tw = new FileWriter(outputFileName);
            
            RowCreator rw = new RowCreator(rowWidth, tw);

            while (!tr.IsNextCharacterEof())
            {
                Token token = TokenProcessor.CreateToken(tr.ProcessNextCharacter());
                rw.ProcessToken(token);
            }

            rw.EndFile();
            tr.Close();
            tw.Close();
        }
        catch (InvalidFileInputException)
        {
            Console.WriteLine("File Error");
        }
        catch (InvalidArgumentException)
        {
            Console.WriteLine("Argument Error");
        }
        catch (Exception ex) when (
            ex is IOException or
                UnauthorizedAccessException or
                NotSupportedException or
                ArgumentException)
        {
            Console.WriteLine("File Error");
        }
    }
}
