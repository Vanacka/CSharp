namespace CSharp;

public interface ITokenProcessor
{
    void ProcessToken(Token token);
    void Finish();
}