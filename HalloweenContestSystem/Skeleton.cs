namespace HalloweenContestSystem
{
    /// <summary>Skeleton creature.</summary>
    public class Skeleton : Creature
    {
        /// <summary>Create a new Skeleton.</summary>
        public Skeleton(string name, User owner) : base(name, owner) { }

        /// <summary>Returns the skeleton's laugh.</summary>
        public override string Laugh() => "Rattle!";

        /// <summary>
        /// Returns the performance description for a skeleton.
        /// Must showcase movements of the bones (per exam instructions).
        /// </summary>
        public override string Perform() => $"{Name} showcases spooky bone-rattling movements!";
    }
}