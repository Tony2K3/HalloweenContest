using System.Collections.ObjectModel;

namespace HalloweenContestSystem
{
    /// <summary>Organizer user who can create contests.</summary>
    public class Organizer : User
    {
        /// <summary>Contests this organizer manages.</summary>
        public ObservableCollection<Contest> MyContests { get; } = new();
    }
}