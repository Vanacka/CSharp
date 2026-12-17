/*

UNIT TESTY
 
namespace TextJustifingTests;

using System;
using System.Collections.Generic;
using System.IO;
using CSharp;
using CSharp.MultiFileTextJustifier;
using Xunit;
    

public class TempDirectory
{
    public string Path { get; }

    public TempDirectory()
    {
        Path = Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(Path);
    }

    public string File(string name)
    {
        return System.IO.Path.Combine(Path, name);
    }

    public string Create(string name, string content)
    {
        string fullPath = File(name);
        System.IO.File.WriteAllText(fullPath, content);
        return fullPath;
    }

    public void Remove()
    {
        if (Directory.Exists(Path))
        {
            Directory.Delete(Path, true);
        }
    }
}


public class MultiFileTextJustifingTests
{
    private static List<Token> ReadAll(ITokenReader reader)
    {
        List<Token> tokens = new List<Token>();
        while (true)
        {
            Token token = reader.ReadNextToken();
            if (token.Type == TokenType.EndOfFile)
            {
                break;
            }
            tokens.Add(token);
        }
        return tokens;
    }

    private static List<string> ReadWords(ITokenReader reader)
    {
        List<string> words = new List<string>();
        List<Token> tokens = ReadAll(reader);
        foreach (Token token in tokens)
        {
            if (token.Type == TokenType.Word)
            {
                words.Add(token.Value);
            }
        }
        return words;
    }
    
    [Fact]
    public void NoFilesReturnsEndOfFile()
    {
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[0]);

        Token token = reader.ReadNextToken();

        Assert.Equal(TokenType.EndOfFile, token.Type);
    }

    [Fact]
    public void SingleFileReturnsTokensInOrder()
    {
        TempDirectory dir = new TempDirectory();
        string a = dir.Create("a.in", "ab cd");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { a });

        List<Token> tokens = ReadAll(reader);
        dir.Remove();

        Assert.Equal(3, tokens.Count);
        Assert.Equal(TokenType.Word, tokens[0].Type);
        Assert.Equal("ab", tokens[0].Value);
        Assert.Equal(TokenType.WhiteSpace, tokens[1].Type);
        Assert.Equal(TokenType.Word, tokens[2].Type);
        Assert.Equal("cd", tokens[2].Value);
    }

    [Fact]
    public void FilesAreReadInGivenOrder()
    {
        TempDirectory dir = new TempDirectory();
        string a = dir.Create("a.in", "first");
        string b = dir.Create("b.in", "second");
        string c = dir.Create("c.in", "third");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { c, a, b });

        List<string> words = ReadWords(reader);
        dir.Remove();

        Assert.Equal(3, words.Count);
        Assert.Equal("third", words[0]);
        Assert.Equal("first", words[1]);
        Assert.Equal("second", words[2]);
    }

    [Fact]
    public void WordIsNotMergedAcrossFiles()
    {
        TempDirectory dir = new TempDirectory();
        string a = dir.Create("a.in", "ab");
        string b = dir.Create("b.in", "cd");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { a, b });

        List<string> words = ReadWords(reader);
        dir.Remove();

        Assert.Equal(2, words.Count);
        Assert.Equal("ab", words[0]);
        Assert.Equal("cd", words[1]);
    }

    [Fact]
    public void MissingFileIsSkipped()
    {
        TempDirectory dir = new TempDirectory();
        string a = dir.Create("a.in", "ab");
        string missing = dir.File("missing.in");
        string c = dir.Create("c.in", "cd");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { a, missing, c });

        List<string> words = ReadWords(reader);
        dir.Remove();

        Assert.Equal(2, words.Count);
        Assert.Equal("ab", words[0]);
        Assert.Equal("cd", words[1]);
    }

    [Fact]
    public void OnlyMissingFilesReturnEndOfFile()
    {
        TempDirectory dir = new TempDirectory();
        string missing1 = dir.File("missing1.in");
        string missing2 = dir.File("missing2.in");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { missing1, missing2 });

        Token token = reader.ReadNextToken();
        dir.Remove();

        Assert.Equal(TokenType.EndOfFile, token.Type);
    }

    [Fact]
    public void EmptyFilesAreSkipped()
    {
        TempDirectory dir = new TempDirectory();
        string a = dir.Create("a.in", "");
        string b = dir.Create("b.in", "word");
        string c = dir.Create("c.in", "");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { a, b, c });

        List<string> words = ReadWords(reader);
        dir.Remove();

        Assert.Single(words);
        Assert.Equal("word", words[0]);
    }

    [Fact]
    public void EndOfFileIsReturnedRepeatedly()
    {
        TempDirectory dir = new TempDirectory();
        string a = dir.Create("a.in", "ab");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { a });
        ReadAll(reader);

        Token first = reader.ReadNextToken();
        Token second = reader.ReadNextToken();
        dir.Remove();

        Assert.Equal(TokenType.EndOfFile, first.Type);
        Assert.Equal(TokenType.EndOfFile, second.Type);
    }

    [Fact]
    public void NewLinesAreKeptAcrossFiles()
    {
        TempDirectory dir = new TempDirectory();
        string a = dir.Create("a.in", "a\n");
        string b = dir.Create("b.in", "\nb");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { a, b });

        List<Token> tokens = ReadAll(reader);
        dir.Remove();

        Assert.Equal(4, tokens.Count);
        Assert.Equal(TokenType.Word, tokens[0].Type);
        Assert.Equal(TokenType.NewLine, tokens[1].Type);
        Assert.Equal(TokenType.NewLine, tokens[2].Type);
        Assert.Equal(TokenType.Word, tokens[3].Type);
    }

    [Fact]
    public void FileIsOpenedOnlyWhenItsTurnComes()
    {
        TempDirectory dir = new TempDirectory();
        string a = dir.Create("a.in", "ab");
        string later = dir.File("later.in");
        MultiFileTokenReader reader = new MultiFileTokenReader(new string[] { a, later });

        Token first = reader.ReadNextToken();

        File.WriteAllText(later, "cd");

        Token second = reader.ReadNextToken();
        dir.Remove();

        Assert.Equal("ab", first.Value);
        Assert.Equal(TokenType.Word, second.Type);
        Assert.Equal("cd", second.Value);
    }
}*/