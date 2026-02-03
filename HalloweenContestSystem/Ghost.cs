namespace HalloweenContestSystem
{
    /// <summary>Ghost creature.</summary>
    public class Ghost : Creature
    {
        /// <summary>Create a new Ghost.</summary>
        public Ghost(string name, User owner) : base(name, owner) { }

        /// <summary>Returns the ghost's signature laugh.</summary>
        public override string Laugh() => "Wooo!";

        /// <summary>
        /// Returns the performance description for a ghost.
        /// Must showcase supernatural behaviors (per exam instructions).
        /// </summary>
        public override string Perform() => $"{Name} showcases eerie supernatural behaviors!";
    }
}