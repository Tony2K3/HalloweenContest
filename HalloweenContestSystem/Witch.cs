namespace HalloweenContestSystem
{
    /// <summary>
    /// Represents a Witch creature.
    /// </summary>
    public class Witch : Creature
    {
        /// <summary>
        /// Initializes a new Witch instance.
        /// </summary>
        /// <param name="name">The witch's name.</param>
        /// <param name="owner">The witch's owner.</param>
        public Witch(string name, User owner) : base(name, owner) { }
        
        /// <summary>
        /// Returns the witch's laugh sound.
        /// </summary>
        /// <returns>The witch's laugh: "Cackle!"</returns>
        public override string Laugh() => "Cackle!";
        
        /// <summary>
        /// Performs the witch's special action.
        /// </summary>
        /// <returns>A description of the witch's magical performance.</returns>
        public override string Perform() => $"{Name} showcases spectacular magical powers!";
    }
}