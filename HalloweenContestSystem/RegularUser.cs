using System.Collections.ObjectModel;

namespace HalloweenContestSystem
{
    /// <summary>Regular user with creature ownership.</summary>
    public class RegularUser : User
    {
        /// <summary>Creatures owned by this user.</summary>
        public ObservableCollection<Creature> MyCreatures { get; } = new();
    }
}