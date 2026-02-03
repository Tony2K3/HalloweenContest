using System;
using System.Collections.Generic;
using System.Linq;

namespace HalloweenContestSystem
{
    /// <summary>
    /// Central data management class.
    /// </summary>
    public sealed class DataManager
    {
        private static readonly Lazy<DataManager> _instance = new(() => new DataManager());
        
        /// <summary>
        /// Gets the singleton instance.
        /// </summary>
        public static DataManager Instance => _instance.Value;

        /// <summary>
        /// List of all users.
        /// </summary>
        public List<User> Users { get; } = new();
        
        /// <summary>
        /// List of all creatures.
        /// </summary>
        public List<Creature> Creatures { get; } = new();
        
        /// <summary>
        /// List of all contests.
        /// </summary>
        public List<Contest> Contests { get; } = new();

        /// <summary>
        /// Event raised when data changes.
        /// </summary>
        public event EventHandler? DataChanged;

        private DataManager()
        {
            var organizer = new Organizer
            {
                Name = "organizer",
                Email = "organizer",
                Username = "organizer",
                Password = "organizer",
                IsOrganizer = true
            };

            Users.Add(organizer);
        }

        /// <summary>
        /// Notifies listeners of data changes.
        /// </summary>
        public void NotifyChange() => DataChanged?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="name">User's name.</param>
        /// <param name="email">User's email.</param>
        /// <param name="username">Username.</param>
        /// <param name="password">Password.</param>
        /// <param name="organizer">True if user is organizer.</param>
        /// <returns>The created user, or null if username exists.</returns>
        public User? RegisterUser(string name, string email, string username, string password, bool organizer = false)
        {
            if (Users.Any(u => u.Username == username)) return null;

            User user = organizer ? new Organizer() : new RegularUser();
            user.Name = name;
            user.Email = email;
            user.Username = username;
            user.Password = password;
            user.IsOrganizer = organizer;

            Users.Add(user);
            NotifyChange();
            return user;
        }

        /// <summary>
        /// Attempts to log in a user.
        /// </summary>
        /// <param name="username">Username.</param>
        /// <param name="password">Password.</param>
        /// <returns>The logged-in user, or null.</returns>
        public User? Login(string username, string password)
            => Users.FirstOrDefault(u => u.Username == username && u.Password == password);

        /// <summary>
        /// Gets all open contests.
        /// </summary>
        /// <returns>Enumerable of open contests.</returns>
        public IEnumerable<Contest> GetOpenContests() =>
            Contests.Where(c => c.Status == ContestStatus.Open);

        /// <summary>
        /// Gets all approved creatures.
        /// </summary>
        /// <returns>Enumerable of approved creatures.</returns>
        public IEnumerable<Creature> GetApprovedCreatures() =>
            Creatures.Where(c => c.Status == CreatureStatus.Approved);

        /// <summary>
        /// Creates a new contest.
        /// </summary>
        /// <param name="name">Contest name.</param>
        /// <param name="description">Contest description.</param>
        /// <param name="criteria">Contest criteria.</param>
        /// <param name="owner">The organizer owner.</param>
        /// <returns>The created contest.</returns>
        public Contest CreateContest(string name, string description, IEnumerable<string> criteria, Organizer owner)
        {
            var c = new Contest { Name = name, Description = description };
            foreach (var crit in criteria) c.Criteria.Add(crit);
            Contests.Add(c);
            owner.MyContests.Add(c);
            NotifyChange();
            return c;
        }

        /// <summary>
        /// Finalizes a contest and computes results.
        /// </summary>
        /// <param name="contest">The contest to finalize.</param>
        /// <returns>Ordered results with creature and average score.</returns>
        public IEnumerable<(Creature creature, double avgScore)> FinalizeContest(Contest contest)
        {
            var results = new List<(Creature, double)>();
            foreach (var creature in contest.RegisteredCreatures)
            {
                var votesForCreature = contest.Votes.Where(v => v.Creature == creature).ToList();
                if (!votesForCreature.Any())
                    results.Add((creature, 0.0));
                else
                    results.Add((creature, votesForCreature.Average(v => v.TotalScore)));
            }

            var ordered = results.OrderByDescending(r => r.Item2).ToList();
            contest.Close();
            NotifyChange();
            return ordered;
        }

        /// <summary>
        /// Casts a vote in a contest.
        /// </summary>
        /// <param name="contest">The contest to vote in.</param>
        /// <param name="vote">The vote to cast.</param>
        /// <exception cref="InvalidOperationException">Thrown if contest not open or user already voted.</exception>
        public void CastVote(Contest contest, Vote vote)
        {
            if (contest.Status != ContestStatus.Open)
                throw new InvalidOperationException("Contest not open");

            if (contest.Votes.Any(v => v.Voter == vote.Voter))
                throw new InvalidOperationException("User already voted in this contest");

            contest.Votes.Add(vote);
            NotifyChange();
        }
    }
}