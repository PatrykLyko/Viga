namespace Viga.Games.Millionaires.Entities;

using Viga.Core.Entities;

public class MillionaireQuestion : Entity
{
    private readonly List<MillionaireAnswer> _answers;

    public string Text { get; }
    public IReadOnlyList<MillionaireAnswer> Answers => _answers;

    public string? ImagePath { get; }

   // public QuestionRange Range { get; }

    public MillionaireQuestion(
        string text,
        IEnumerable<MillionaireAnswer> answers,
     //   QuestionRange range,
        string? imagePath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentNullException.ThrowIfNull(answers);

        _answers = answers.ToList();

        if (_answers.Count != 4)
            throw new ArgumentException("Question must contain exactly four answers.");

        if (_answers.Count(a => a.IsCorrect) != 1)
            throw new ArgumentException("Question must contain exactly one correct answer.");

        if (_answers.Select(a => a.Text)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() != 4)
            throw new ArgumentException("Answer texts must be unique.");

        Text = text;
      //  Range = range;
        ImagePath = imagePath;
    }
}