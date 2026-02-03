using System;

namespace HalloweenContestSystem
{
    /// <summary>Base user for the system.</summary>
    public class User
    {
        /// <summary>Full name.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Email address.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Unique username.</summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>Plain password (demo only). Do not store in real apps.</summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>True if this user has organizer privileges.</summary>
        public bool IsOrganizer { get; set; }
    }
}