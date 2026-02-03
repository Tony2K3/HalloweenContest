using ReactiveUI;
using System;

namespace HalloweenContestSystem.ViewModels;

/// <summary>
/// Contest result showing creature and average score (feature 15).
/// </summary>
public class ContestResult : ReactiveObject
{
    /// <summary>
    /// Creature that received this score.
    /// </summary>
    public Creature Creature { get; }

    /// <summary>
    /// Average score across all votes for this creature.
    /// </summary>
    public double AverageScore { get; }

    /// <summary>
    /// Creates a new contest result.
    /// </summary>
    /// <param name="creature">Creature.</param>
    /// <param name="averageScore">Average score.</param>
    public ContestResult(Creature creature, double averageScore)
    {
        Creature = creature ?? throw new ArgumentNullException(nameof(creature));
        AverageScore = averageScore;
    }
}