namespace TextJustifingTests;

public class UnitTest1
{
    [Fact]
    public void ShortTextFitsOnOneLine()
    {
        // Arrange
        var reader = new StringReader("""
                                      ahoj svete
                                      """);
        var writer = new StringWriter();
        var formatter = new TextFormatter(reader, writer, 20);

        // Act
        formatter.Run();

        // Assert
        Assert.Equal("ahoj svete" + writer.NewLine, writer.ToString());
    }
}