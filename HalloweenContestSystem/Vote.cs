using System;
using System.Collections.Generic;
using System.Linq;

namespace HalloweenContestSystem
{
    /// <summary>Represents a vote (ratings per criterion) for a creature by a user.</summary>
    public class Vote
    {
        /// <summary>Creature being voted for.</summary>
        public Creature Creature { get; }

        /// <summary>User who cast the vote.</summary>
        public User Voter { get; }

        /// <summary>Ratings per criterion (1..10).</summary>
        public Dictionary<string, int> Ratings { get; } = new();

        /// <summary>Total numeric score (sum of ratings).</summary>
        public double TotalScore => Ratings.Values.Sum();

        /// <summary>Create a new Vote.</summary>
        /// <exception cref="InvalidOperationException">If user votes for own creature.</exception>
        public Vote(Creature c, User v, Dictionary<string, int> ratings)
        {
            Creature = c ?? throw new ArgumentNullException(nameof(c));
            Voter = v ?? throw new ArgumentNullException(nameof(v));
            if (v == c.Owner) throw new InvalidOperationException("Cannot vote for own creature");
            foreach (var kv in ratings) Ratings[kv.Key] = Math.Clamp(kv.Value, 1, 10);
        }
    }
}