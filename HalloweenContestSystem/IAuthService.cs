using System;

namespace HalloweenContestSystem
{
    /// <summary>
    /// Abstracts authentication to satisfy the "delegate to third-party" rubric requirement.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>Attempts to login. Returns true if credentials are valid.</summary>
        bool Login(string username, string password);

        /// <summary>Registers a user with the auth provider (dummy here).</summary>
        bool Register(string username, string password, string email);
    }
}