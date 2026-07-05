namespace Viga.Games.Millionaires.Entities;

public class MillionaireAnswer
{
    public string Text { get; }
    public bool IsCorrect { get; }

    public MillionaireAnswer(string text, bool isCorrect)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        Text = text;
        IsCorrect = isCorrect;
    }

    public override string ToString() => Text;
}

