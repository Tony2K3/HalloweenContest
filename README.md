## Online Halloween Contest System 

This project is my implementation of the Online Halloween Contest System for the Cpt S 321 Fall 2025 final exam. The application is written in C# with a GUI (WinForms or Avalonia, depending on your choice) and follows an MVVM-style separation between UI, view models, and domain models where appropriate.
​

# How to Run
Open the solution in Visual Studio / Rider.

Restore NuGet packages if prompted.

Set the GUI project as the startup project.

Build and run (Debug configuration).

The main window will open with tabs for:

Public view (registration/login, contests, creatures).

Creature management (registered users).

Contest management (organizers).
​

# Implemented Features
Below is how my implementation maps to the exam feature list.
​

Guest Features (no authentication)
1. Register / Create an account

Public UI form for name, email, username, password.

New users are stored in memory and validated (no duplicate usernames, required fields).
​

2. Login

Login panel lets a user enter username and password.

Logic is routed through a small wrapper that represents the third‑party authentication library (exam assumption).
​

3. View all contests

Public tab lists all open contests with name, description, and scoring criteria.

Shows registered creatures for each open contest.
​

4. View all existing creatures

Public tab shows all approved creatures (Witch, Ghost, Skeleton, etc.).

Each creature has a name, laugh, and perform behavior; the UI calls Perform() to display the creature’s performance text.
​

Registered User Features (after login)
5. Create a creature

Logged‑in users can create new creatures of supported types (Witch, Ghost, Skeleton).

New creatures start in a Pending state and are not visible in the public search until approved by an organizer.
​

6. Edit an existing creature

Users can edit their own creatures (name, type‑specific info) while the creature is not registered for any contest.

Once a creature is registered (immutable), the edit controls are disabled.
​

7. Register a creature for a contest

Users can select one of their creatures and register it into one or more open contests.

When registered, the creature becomes immutable (cannot be edited).
​

8. Unregister a creature from a contest

Users can unregister their own creatures from an open contest.

After unregistering, the creature becomes editable again (as long as it is not in any other contest).
​

9. Cast a vote for a contest

For each open contest, a logged‑in user can select exactly one creature and assign a score for every contest criterion.

Basic input validation ensures all criteria are rated and disallows invalid votes (e.g., missing ratings).
​

10. Manage profile

(If you implemented it) Users can edit their name/email/password on a profile screen.

(If not implemented) This feature is not implemented; see Missing Features below.
​

Organizer Features
11. Create a contest

Organizers can create new contests by providing name, description, and one or more criteria (e.g., “spine‑tingling”, “uniqueness”).
​

12. Open a contest

Organizers can change a contest status to Open so creatures can register and users can vote.
​

13. Cancel a contest

Organizers can cancel a contest.

The system marks the contest as Cancelled and (conceptually) notifies all users with registered creatures (represented in the UI by a status/message).
​

14. Approve a creature

Organizers see a list of pending creatures and can approve them.

Approved creatures become visible in the public creature search and can participate in contests.
​

15. Finalize contest results

Organizers can close a contest and compute average scores for each registered creature across all votes.

The UI displays the ranking and highlights the winner(s) based on the highest average score.
​

Update this section so it lists exactly the 10+ features you actually finished, and remove any bullets that don’t apply.

Missing or Partially Implemented Features
Any feature from 1–15 that is not fully implemented is documented here.
Examples (edit as needed):

Profile management (Feature 10) not implemented as a dedicated screen.

Contest cancellation does not actually send notifications; it only updates contest status in the UI.

No persistent storage; all data is in memory only and is lost when the app closes (allowed by the exam).
​

Architecture and Design Notes
Domain model

HalloweenCreature base class with subclasses like Witch, Ghost, Skeleton that override Perform() and Laugh() using polymorphism.
​

Contest and ContestCriterion model the different contest types and their scoring criteria.

User/Organizer (or roles on a single User type) represent different permissions.
​

Patterns and principles

Polymorphism and inheritance for creatures (GRASP Polymorphism).

Separation of concerns: UI (Views) vs. ViewModels vs. Models.

Repository/manager class (e.g., DataManager) centralizes storage and operations on users, creatures, contests, and votes.
​

Authentication

The login flow delegates to a simplified service that stands in for a third‑party authentication library, as required by the exam statement.
​

If you used specific patterns (Strategy for scoring, Observer-like updates for views, etc.), mention them briefly here.

Testing
Unit tests are written using NUnit (if you added a test project).

Covered cases include:

Creating and registering creatures (normal and error cases).

Voting and average score calculation for contests.

State transitions such as Pending → Approved, Open → Closed/Cancelled.
​

If you only did minimal tests, mention what is actually covered.
