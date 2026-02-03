using ReactiveUI;
using System;

namespace HalloweenContestSystem.ViewModels;

/// <summary>
/// Single criterion rating for voting UI.
/// </summary>
public class RatingEntry : ReactiveObject
{
    /// <summary>
    /// Criterion name.
    /// </summary>
    public string Criterion { get; }

    private int _score;
    
    /// <summary>
    /// Score for this criterion.
    /// </summary>
    public int Score
    {
        get => _score;
        set => this.RaiseAndSetIfChanged(ref _score, value);
    }
    
    /// <summary>
    /// Score as text.
    /// </summary>
    public string ScoreText
    {
        get => _score.ToString();
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            if (int.TryParse(value, out var n))
            {
                if (n < 1) n = 1;
                if (n > 10) n = 10;
                Score = n;
                this.RaisePropertyChanged(nameof(ScoreText));
            }
        }
    }

    /// <summary>
    /// Creates a new rating entry.
    /// </summary>
    /// <param name="criterion">Criterion name.</param>
    /// <param name="initialScore">Initial score.</param>
    public RatingEntry(string criterion, int initialScore)
    {
        Criterion = criterion ?? throw new ArgumentNullException(nameof(criterion));
        _score = initialScore;
    }
}