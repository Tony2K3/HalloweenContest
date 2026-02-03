using System;

namespace HalloweenContestSystem
{
    /// <summary>
    /// Factory for creating creatures.
    /// </summary>
    public static class CreatureFactory
    {
        /// <summary>
        /// Creates a creature of the specified type.
        /// </summary>
        /// <param name="type">The creature type.</param>
        /// <param name="name">The creature name.</param>
        /// <param name="owner">The creature owner.</param>
        /// <returns>The created creature.</returns>
        /// <exception cref="ArgumentException">Thrown for unknown creature types.</exception>
        public static Creature Create(string type, string name, User owner) =>
            type.ToLower() switch
            {
                "witch" => new Witch(name, owner),
                "ghost" => new Ghost(name, owner),
                "skeleton" => new Skeleton(name, owner),
                _ => throw new ArgumentException("Unknown type", nameof(type))
            };
    }
}