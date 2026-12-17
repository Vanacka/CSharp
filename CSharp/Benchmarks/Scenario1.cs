using BenchmarkDotNet.Attributes;

public class Scenario1
{
    private IDictionary<string, int> _wordToCountDictionary;
    
    [IterationSetup]
    public void Setup()
    {
        _wordToCountDictionary =  new Dictionary<string, int>();
    }

    private const string one = "one";
    private const string two = "two";
    private const string three = "three";
    public void IncrementWordCount_V1(string word)
    {
        try
        {
            _wordToCountDictionary[word]++;
        }
        catch (KeyNotFoundException)
        {
            _wordToCountDictionary[word] = 1;
        }
    }

    public void IncrementWordCount_V2(string word)
    {
        if (_wordToCountDictionary.ContainsKey(word))
        {
            _wordToCountDictionary[word]++;
        }
        else
        {
            _wordToCountDictionary[word] = 1;
        }
    }
    
    public void IncrementWordCount_V3(string word)
    {
        _ = _wordToCountDictionary.TryGetValue(word, out int value);     // If not found, value == default(int) == 0
        value++;
        _wordToCountDictionary[word] = value;
    }
    
    [Benchmark]
    public void IncrementV1()
    {
        IncrementWordCount_V1(one);
        IncrementWordCount_V1(one);
    }
    
    [Benchmark]
    public void IncrementV2()
    {
        IncrementWordCount_V2(two);
        IncrementWordCount_V2(two);
    }
    
    [Benchmark]
    public void IncrementV3() {
        IncrementWordCount_V3(three);
        IncrementWordCount_V3(three);
    }
}