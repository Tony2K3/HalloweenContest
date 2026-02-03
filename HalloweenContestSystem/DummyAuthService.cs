using System.Collections.Generic;

namespace HalloweenContestSystem
{
    /// <summary>
    /// Minimal in-memory authentication service.
    /// </summary>
    public class DummyAuthService : IAuthService
    {
        private readonly HashSet<string> _users = new();

        /// <summary>
        /// Attempts to log in a user.
        /// </summary>
        /// <param name="username">The username.</param>
        /// <param name="password">The password (ignored).</param>
        /// <returns>True if user exists.</returns>
        public bool Login(string username, string password)
        {
            return _users.Contains(username);
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="username">The username.</param>
        /// <param name="password">The password.</param>
        /// <param name="email">The email.</param>
        /// <returns>True if registration succeeded.</returns>
        public bool Register(string username, string password, string email)
        {
            if (_users.Contains(username)) return false;
            _users.Add(username);
            return true;
        }
    }
}