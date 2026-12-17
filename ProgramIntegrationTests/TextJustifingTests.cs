/**/using CSharp;

namespace TextJustifingTests;


public class TextJustifingTests
{
    [Fact]
    public void InvalidWidthStringArgumentError()
    {
        // Arrange
        var console = new StringWriter();
        var app = new TextJustifyApplication(console);

        // Act
        app.Run(new[] {"plain.txt", "format.txt", "haboshbaboshbomboclat"});

        // Assert
        Assert.Equal("Argument Error" + console.NewLine, console.ToString());
    }
    
    [Fact]
    public void InvalidWidthNegativeNumberArgumentError()
    {
        // Arrange
        var console = new StringWriter();
        var app = new TextJustifyApplication(console);

        // Act
        app.Run(new[] {"plain.txt", "format.txt", "-67"});

        // Assert
        Assert.Equal("Argument Error" + console.NewLine, console.ToString());
    }
    
    [Fact]
    public void InvalidNumberOfArgumentsArgumentError()
    {
        // Arrange
        var console = new StringWriter();
        var app = new TextJustifyApplication(console);

        // Act
        app.Run(new[] {"plain.txt", "format.txt", "-67", "bomboclat", "ESO", "PESO"});

        // Assert
        Assert.Equal("Argument Error" + console.NewLine, console.ToString());
    }
    
    [Fact]
    public void InputFileDoesNotExistFileError()
    {
        // Arrange
        var console = new StringWriter();
        var app = new TextJustifyApplication(console);

        // Act
        app.Run(new[] {"bomboclat.txt", "format.txt", "67"});

        // Assert
        Assert.Equal("File Error" + console.NewLine, console.ToString());
    }
    
    [Fact]
    public void ShortTextFitsOnOneLine()
    {
        // Arrange
        var reader = new StringReader("""
                                      ahoj svete
                                      """);
        var writer = new StringWriter();
        var formatter = new TextJustifier(reader, writer, 20);

        // Act
        formatter.Run();

        // Assert
        Assert.Equal("ahoj svete" + writer.NewLine, writer.ToString());
    }
    
    [Fact]
    public void EmptyInputFile()
    {
        // Arrange
        var reader = new StringReader("""
                                      
                                      """);
        var writer = new StringWriter();
        var formatter = new TextJustifier(reader, writer, 6);

        // Act
        formatter.Run();

        // Assert
        Assert.Equal("", writer.ToString());
    }
    
    [Fact]
    public void WordBiggerThanRowWidth()
    {
        // Arrange
        var reader = new StringReader("""
                                      poke bomboclat po
                                      jop   
                                      """);
        var writer = new StringWriter();
        var formatter = new TextJustifier(reader, writer, 7);

        // Act
        formatter.Run();

        // Assert
        Assert.Equal("poke" + writer.NewLine + "bomboclat" + writer.NewLine + "po jop" + writer.NewLine, writer.ToString());
    }
    
    [Fact]
    public void LoremIpsumTest()
    {
        // Arrange
        using TextReader reader = File.OpenText("LoremIpsum.txt");
        var writer = new StringWriter();
        var formatter = new TextJustifier(reader, writer, 40);
        string expected = File.ReadAllText("LoremIpsum_Aligned.txt");

        // Act
        formatter.Run();

        // Assert
        Assert.Equal(expected, writer.ToString());
    }
    
    [Fact]
    public void ExtraSpacesGoToLeftGapsFirst()
    {
        // Arrange
        var reader = new StringReader("ab cd ef gh ij");
        var writer = new StringWriter();
        var formatter = new TextJustifier(reader, writer, 12);

        // Act
        formatter.Run();

        // Assert
        Assert.Equal("ab  cd ef gh\nij\n", writer.ToString());
    }
    
    [Fact]
    public void MultipleBlankLinesProduceSingleBlankLine()
    {
        // Arrange
        var reader = new StringReader("aaa bbb\n\n\n   \nccc");
        var writer = new StringWriter();
        var formatter = new TextJustifier(reader, writer, 10);

        // Act
        formatter.Run();

        // Assert
        Assert.Equal("aaa bbb\n\nccc\n", writer.ToString());
    }
    
    [Fact]
    public void TabsAndTrailingWhitespaceAreRemoved()
    {
        // Arrange
        var reader = new StringReader("a   b \t c\n\n  d  ");
        var writer = new StringWriter();
        var formatter = new TextJustifier(reader, writer, 3);

        // Act
        formatter.Run();

        // Assert
        Assert.Equal("a b\nc\n\nd\n", writer.ToString());
    }
}
/**/