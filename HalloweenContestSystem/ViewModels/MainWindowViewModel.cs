using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using ReactiveUI;

namespace HalloweenContestSystem.ViewModels
{
    /// <summary>
    /// ViewModel for the main window managing the Halloween contest system.
    /// Handles user authentication, creature management, contest management, voting, and results computation.
    /// Implements the MVVM pattern to separate UI logic from business logic.
    /// </summary>
    public class MainWindowViewModel : ReactiveObject
    {
        /// <summary>
        /// Singleton instance of the data manager handling data operations.
        /// Uses the Singleton pattern to ensure only one instance exists throughout the application.
        /// </summary>
        private readonly DataManager _dataManager = DataManager.Instance;

        /// <summary>
        /// Authentication service used to register and login users.
        /// Follows the Dependency Inversion Principle by depending on an abstraction (IAuthService).
        /// </summary>
        private readonly IAuthService _authService;
        
        /// <summary>
        /// Collection of creatures pending approval by organizers.
        /// Implements the Observer pattern through ObservableCollection for UI data binding.
        /// </summary>
        public ObservableCollection<Creature> PendingCreatures { get; } = new();
        
        /// <summary>
        /// Command to approve a pending creature for public visibility.
        /// Uses ReactiveUI's ReactiveCommand for reactive programming patterns.
        /// </summary>
        public ReactiveCommand<Creature, Unit> ApproveCreatureCommand { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class with a dummy authentication service.
        /// Provides a default constructor for design-time or testing scenarios.
        /// </summary>
        public MainWindowViewModel() : this(new DummyAuthService())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class with the specified authentication service.
        /// </summary>
        /// <param name="auth">The authentication service implementation to use.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="auth"/> is null.</exception>
        public MainWindowViewModel(IAuthService auth)
        {
            _authService = auth ?? throw new ArgumentNullException(nameof(auth));
            _dataManager.DataChanged += OnDataChanged;
            _contestRegMessage = string.Empty;
            
            // Initialize commands using the Command pattern for UI actions
            RegisterCommand = ReactiveCommand.Create(RegisterAndLogin);
            CreateCreatureCommand = ReactiveCommand.Create(CreateCreature);
            CreateContestCommand = ReactiveCommand.Create(CreateContest);
            OpenContestCommand = ReactiveCommand.Create<Contest>(OpenContest);
            CancelContestCommand = ReactiveCommand.Create<Contest>(CancelContest);
            FinalizeContestCommand = ReactiveCommand.Create<Contest>(FinalizeContest);
            RegisterCreatureCommand = ReactiveCommand.Create(RegisterSelectedCreatureForContest);
            UnregisterCreatureCommand = ReactiveCommand.Create(UnregisterSelectedCreatureFromContest);
            SubmitVoteCommand = ReactiveCommand.Create(SubmitVote);
            ComputeResultsCommand = ReactiveCommand.Create(ComputeResults);
            ApproveCreatureCommand = ReactiveCommand.Create<Creature>(ApproveCreature);

            RefreshEverything();
        }
        
        /// <summary>
        /// Handles the DataChanged event from DataManager to refresh all UI data.
        /// Implements the Observer pattern for reactive data updates.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains no event data.</param>
        private void OnDataChanged(object? sender, EventArgs e) => RefreshEverything();
        
        /// <summary>
        /// Message displayed during creature registration for contests operations.
        /// Uses ReactiveUI property change notification.
        /// </summary>
        private string _contestRegMessage;
        
        /// <summary>
        /// Gets or sets the message displayed during creature registration for contests.
        /// </summary>
        public string ContestRegMessage
        {
            get => _contestRegMessage;
            set => this.RaiseAndSetIfChanged(ref _contestRegMessage, value);
        }


        /// <summary>
        /// Index of the currently selected tab in the main window.
        /// Used for navigation between different views (Registration, Creature Management, etc.).
        /// </summary>
        private int _selectedTabIndex;
        
        /// <summary>
        /// Gets or sets the index of the currently selected tab.
        /// </summary>
        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set => this.RaiseAndSetIfChanged(ref _selectedTabIndex, value);
        }

        /// <summary>
        /// Collection of all currently open contests available for voting and registration.
        /// </summary>
        public ObservableCollection<Contest> OpenContests { get; } = new();
        
        /// <summary>
        /// Collection of all contests in the system regardless of status.
        /// </summary>
        public ObservableCollection<Contest> AllContests { get; } = new();
        
        /// <summary>
        /// Collection of all creatures that have been approved by organizers.
        /// </summary>
        public ObservableCollection<Creature> ApprovedCreatures { get; } = new();
        
        /// <summary>
        /// Collection of creatures belonging to the currently logged-in regular user.
        /// </summary>
        public ObservableCollection<Creature> MyCreatures { get; } = new();
        
        /// <summary>
        /// The currently logged-in user, or null if no user is logged in.
        /// Implements the State pattern through different user types (RegularUser, Organizer).
        /// </summary>
        private User? _currentUser;
        
        /// <summary>
        /// Gets or sets the currently logged-in user.
        /// When set, triggers a refresh of all UI data and updates dependent properties.
        /// </summary>
        public User? CurrentUser
        {
            get => _currentUser;
            set
            {
                this.RaiseAndSetIfChanged(ref _currentUser, value);
                RefreshEverything();  
                this.RaisePropertyChanged(nameof(IsOrganizerLoggedIn));
                this.RaisePropertyChanged(nameof(CanCreateCreature));
                this.RaisePropertyChanged(nameof(CanCreateContest));
                this.RaisePropertyChanged(nameof(CanSubmitVote));
            }
        }

        /// <summary>
        /// Gets a value indicating whether an organizer is currently logged in.
        /// Used to enable/disable organizer-specific features in the UI.
        /// </summary>
        public bool IsOrganizerLoggedIn => CurrentUser is Organizer;

        /// <summary>
        /// User's name input during registration.
        /// </summary>
        private string _registerName = string.Empty;
        
        /// <summary>
        /// Gets or sets the name input during user registration.
        /// </summary>
        public string RegisterName
        {
            get => _registerName;
            set => this.RaiseAndSetIfChanged(ref _registerName, value);
        }

        /// <summary>
        /// User's email input during registration.
        /// </summary>
        private string _registerEmail = string.Empty;
        
        /// <summary>
        /// Gets or sets the email input during user registration.
        /// </summary>
        public string RegisterEmail
        {
            get => _registerEmail;
            set => this.RaiseAndSetIfChanged(ref _registerEmail, value);
        }

        /// <summary>
        /// Username input during registration or login.
        /// </summary>
        private string _registerUserNameInput = string.Empty;
        
        /// <summary>
        /// Gets or sets the username input during registration or login.
        /// </summary>
        public string RegisterUserNameInput
        {
            get => _registerUserNameInput;
            set => this.RaiseAndSetIfChanged(ref _registerUserNameInput, value);
        }

        /// <summary>
        /// Password input during registration or login.
        /// </summary>
        private string _registerPassword = string.Empty;
        
        /// <summary>
        /// Gets or sets the password input during registration or login.
        /// </summary>
        public string RegisterPassword
        {
            get => _registerPassword;
            set => this.RaiseAndSetIfChanged(ref _registerPassword, value);
        }

        /// <summary>
        /// Message displayed during registration/login operations.
        /// </summary>
        private string _registerMessage = string.Empty;
        
        /// <summary>
        /// Gets or sets the message displayed during registration/login operations.
        /// </summary>
        public string RegisterMessage
        {
            get => _registerMessage;
            set => this.RaiseAndSetIfChanged(ref _registerMessage, value);
        }

        /// <summary>
        /// Name of the creature being created.
        /// Default value is "Spooky Witch" for better UX.
        /// </summary>
        private string _creatureName = "Spooky Witch";
        
        /// <summary>
        /// Gets or sets the name of the creature being created.
        /// When set, updates the CanCreateCreature property.
        /// </summary>
        public string CreatureName
        {
            get => _creatureName;
            set
            {
                this.RaiseAndSetIfChanged(ref _creatureName, value);
                this.RaisePropertyChanged(nameof(CanCreateCreature));
            }
        }

        /// <summary>
        /// Index of the selected creature type in the UI dropdown.
        /// 0 = witch, 1 = ghost, 2 = skeleton.
        /// </summary>
        private int _selectedCreatureTypeIndex;
        
        /// <summary>
        /// Gets or sets the index of the selected creature type.
        /// </summary>
        public int SelectedCreatureTypeIndex
        {
            get => _selectedCreatureTypeIndex;
            set => this.RaiseAndSetIfChanged(ref _selectedCreatureTypeIndex, value);
        }

        /// <summary>
        /// Name of the new contest being created.
        /// </summary>
        private string _newContestName = string.Empty;
        
        /// <summary>
        /// Gets or sets the name of the new contest being created.
        /// When set, updates the CanCreateContest property.
        /// </summary>
        public string NewContestName
        {
            get => _newContestName;
            set
            {
                this.RaiseAndSetIfChanged(ref _newContestName, value);
                this.RaisePropertyChanged(nameof(CanCreateContest));
            }
        }

        /// <summary>
        /// Description of the new contest being created.
        /// </summary>
        private string _newContestDescription = string.Empty;
        
        /// <summary>
        /// Gets or sets the description of the new contest being created.
        /// </summary>
        public string NewContestDescription
        {
            get => _newContestDescription;
            set => this.RaiseAndSetIfChanged(ref _newContestDescription, value);
        }

        /// <summary>
        /// Criteria text for the new contest, entered as comma-separated values.
        /// </summary>
        private string _newContestCriteriaText = string.Empty;
        
        /// <summary>
        /// Gets or sets the criteria text for the new contest.
        /// </summary>
        public string NewContestCriteriaText
        {
            get => _newContestCriteriaText;
            set => this.RaiseAndSetIfChanged(ref _newContestCriteriaText, value);
        }

        /// <summary>
        /// The contest currently selected for management operations (register/unregister creatures).
        /// </summary>
        private Contest? _selectedContestForManagement;
        
        /// <summary>
        /// Gets or sets the contest currently selected for management operations.
        /// </summary>
        public Contest? SelectedContestForManagement
        {
            get => _selectedContestForManagement;
            set => this.RaiseAndSetIfChanged(ref _selectedContestForManagement, value);
        }

        /// <summary>
        /// The creature currently selected for registration to a contest.
        /// </summary>
        private Creature? _selectedCreatureToRegister;
        
        /// <summary>
        /// Gets or sets the creature currently selected for registration to a contest.
        /// </summary>
        public Creature? SelectedCreatureToRegister
        {
            get => _selectedCreatureToRegister;
            set => this.RaiseAndSetIfChanged(ref _selectedCreatureToRegister, value);
        }

        /// <summary>
        /// The contest currently selected for voting.
        /// When set, rebuilds the voting ratings UI.
        /// </summary>
        private Contest? _selectedVotingContest;
        
        /// <summary>
        /// Gets or sets the contest currently selected for voting.
        /// </summary>
        public Contest? SelectedVotingContest
        {
            get => _selectedVotingContest;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedVotingContest, value);
                RebuildVotingRatings();
                this.RaisePropertyChanged(nameof(CanSubmitVote));
            }
        }

        /// <summary>
        /// The creature currently selected for voting.
        /// </summary>
        private Creature? _selectedVotingCreature;
        
        /// <summary>
        /// Gets or sets the creature currently selected for voting.
        /// When set, updates the CanSubmitVote property.
        /// </summary>
        public Creature? SelectedVotingCreature
        {
            get => _selectedVotingCreature;
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedVotingCreature, value);
                this.RaisePropertyChanged(nameof(CanSubmitVote));
            }
        }

        /// <summary>
        /// Collection of rating entries for the current voting session.
        /// Each entry corresponds to one criterion of the selected contest.
        /// </summary>
        public ObservableCollection<RatingEntry> VotingRatings { get; } = new();

        /// <summary>
        /// The contest currently selected for results computation.
        /// </summary>
        private Contest? _selectedContestForResults;
        
        /// <summary>
        /// Gets or sets the contest currently selected for results computation.
        /// </summary>
        public Contest? SelectedContestForResults
        {
            get => _selectedContestForResults;
            set => this.RaiseAndSetIfChanged(ref _selectedContestForResults, value);
        }

        /// <summary>
        /// Collection of computed results for the selected contest.
        /// Each result contains a creature and its average score.
        /// </summary>
        public ObservableCollection<ContestResult> CurrentResults { get; } = new();

        /// <summary>
        /// Message displayed during voting operations.
        /// </summary>
        private string _voteMessage = string.Empty;
        
        /// <summary>
        /// Gets or sets the message displayed during voting operations.
        /// </summary>
        public string VoteMessage
        {
            get => _voteMessage;
            set => this.RaiseAndSetIfChanged(ref _voteMessage, value);
        }

        /// <summary>
        /// Command to register a new user or login an existing user.
        /// </summary>
        public ReactiveCommand<Unit, Unit> RegisterCommand { get; }
        
        /// <summary>
        /// Command to create a new creature.
        /// </summary>
        public ReactiveCommand<Unit, Unit> CreateCreatureCommand { get; }
        
        /// <summary>
        /// Command to create a new contest (organizer only).
        /// </summary>
        public ReactiveCommand<Unit, Unit> CreateContestCommand { get; }
        
        /// <summary>
        /// Command to open a contest for registration (organizer only).
        /// </summary>
        public ReactiveCommand<Contest, Unit> OpenContestCommand { get; }
        
        /// <summary>
        /// Command to cancel a contest (organizer only).
        /// </summary>
        public ReactiveCommand<Contest, Unit> CancelContestCommand { get; }
        
        /// <summary>
        /// Command to finalize a contest and compute results (organizer only).
        /// </summary>
        public ReactiveCommand<Contest, Unit> FinalizeContestCommand { get; }
        
        /// <summary>
        /// Command to register a selected creature for a selected contest.
        /// </summary>
        public ReactiveCommand<Unit, Unit> RegisterCreatureCommand { get; }
        
        /// <summary>
        /// Command to unregister a selected creature from a selected contest.
        /// </summary>
        public ReactiveCommand<Unit, Unit> UnregisterCreatureCommand { get; }
        
        /// <summary>
        /// Command to submit a vote for a creature in a contest.
        /// </summary>
        public ReactiveCommand<Unit, Unit> SubmitVoteCommand { get; }
        
        /// <summary>
        /// Command to compute and display results for a selected contest.
        /// </summary>
        public ReactiveCommand<Unit, Unit> ComputeResultsCommand { get; }

        /// <summary>
        /// Refreshes all collections and UI data from the DataManager.
        /// Implements the Update method pattern for synchronizing ViewModel state with Model data.
        /// </summary>
        private void RefreshEverything()
        {
            AllContests.Clear();
            foreach (var contest in _dataManager.Contests)
                AllContests.Add(contest);

            OpenContests.Clear();
            foreach (var contest in _dataManager.GetOpenContests())
                OpenContests.Add(contest);

            ApprovedCreatures.Clear();
            foreach (var creature in _dataManager.GetApprovedCreatures())
                ApprovedCreatures.Add(creature);
            
            PendingCreatures.Clear();
            foreach (var creature in _dataManager.Creatures.Where(c => c.Status == CreatureStatus.Pending))
                PendingCreatures.Add(creature);

            MyCreatures.Clear();
            if (CurrentUser is RegularUser regularUser)
            {
                foreach (var creature in regularUser.MyCreatures)
                    MyCreatures.Add(creature);
            }
        }

        /// <summary>
        /// Handles user registration or login based on input fields.
        /// First attempts login, then falls back to registration if login fails.
        /// </summary>
        /// <remarks>
        /// This method implements the Template Method pattern for authentication flow.
        /// </remarks>
        private void RegisterAndLogin()
        {
            RegisterMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(RegisterUserNameInput) ||
                string.IsNullOrWhiteSpace(RegisterPassword))
            {
                RegisterMessage = "Username and password are required.";
                return;
            }

            // 1) Try login first (no need name/email)
            var existing = _dataManager.Login(RegisterUserNameInput, RegisterPassword);
            if (existing != null)
            {
                CurrentUser = existing;
                RefreshEverything();
                RegisterMessage = $"Logged in as {existing.Username}.";
                // clear input fields
                RegisterUserNameInput = string.Empty;
                RegisterPassword = string.Empty;
                RegisterName = string.Empty;
                RegisterEmail = string.Empty;
                return;
            }

            // 2) If not found, now require name + email to create new account
            if (string.IsNullOrWhiteSpace(RegisterName) ||
                string.IsNullOrWhiteSpace(RegisterEmail))
            {
                RegisterMessage = "Name and email are required for new accounts.";
                return;
            }

            var ok = _authService.Register(RegisterUserNameInput, RegisterPassword, RegisterEmail);
            if (!ok)
            {
                RegisterMessage = "Username already exists.";
                return;
            }

            var user = _dataManager.RegisterUser(RegisterName, RegisterEmail,
                RegisterUserNameInput, RegisterPassword);
            if (user == null)
            {
                RegisterMessage = "Failed to create user.";
                return;
            }

            if (_authService.Login(RegisterUserNameInput, RegisterPassword))
            {
                CurrentUser = user;
                RefreshEverything();
                RegisterMessage = $"Logged in as {user.Username}.";
            }
            else
            {
                RegisterMessage = "Login failed.";
            }
        }

        /// <summary>
        /// Gets a value indicating whether a creature can be created.
        /// Requires a logged-in user and a non-empty creature name.
        /// </summary>
        public bool CanCreateCreature =>
            CurrentUser != null && !string.IsNullOrWhiteSpace(CreatureName);

        /// <summary>
        /// Creates a new creature using the Factory pattern.
        /// The creature is initially in pending status and belongs to the current user.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when no user is logged in or creature name is empty.</exception>
        private void CreateCreature()
        {
            if (CurrentUser is not RegularUser regularUser ||
                string.IsNullOrWhiteSpace(CreatureName))
                return;

            string type = SelectedCreatureTypeIndex switch
            {
                0 => "witch",
                1 => "ghost",
                2 => "skeleton",
                _ => "witch"
            };

            // Uses the Factory Method pattern to create creatures
            var creature = CreatureFactory.Create(type, CreatureName, regularUser);
            _dataManager.Creatures.Add(creature);
            regularUser.MyCreatures.Add(creature);
            _dataManager.NotifyChange();
        }

        /// <summary>
        /// Gets a value indicating whether a contest can be created.
        /// Requires a logged-in organizer and a non-empty contest name.
        /// </summary>
        public bool CanCreateContest =>
            CurrentUser is Organizer && !string.IsNullOrWhiteSpace(NewContestName);

        /// <summary>
        /// Creates a new contest with the specified name, description, and criteria.
        /// Only organizers can create contests.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when no organizer is logged in or contest name is empty.</exception>
        private void CreateContest()
        {
            if (CurrentUser is not Organizer organizer ||
                string.IsNullOrWhiteSpace(NewContestName))
                return;

            var criteria = NewContestCriteriaText
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            _dataManager.CreateContest(NewContestName, NewContestDescription, criteria, organizer);

            // Clear input fields after creation
            NewContestName = string.Empty;
            NewContestDescription = string.Empty;
            NewContestCriteriaText = string.Empty;

            _dataManager.NotifyChange();
        }

        /// <summary>
        /// Opens a contest for creature registration and voting.
        /// </summary>
        /// <param name="contest">The contest to open.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="contest"/> is null.</exception>
        private void OpenContest(Contest contest)
        {
            if (contest == null) throw new ArgumentNullException(nameof(contest));
            contest.Open();
            _dataManager.NotifyChange();
        }

        /// <summary>
        /// Cancels a contest and notifies all participants.
        /// </summary>
        /// <param name="contest">The contest to cancel.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="contest"/> is null.</exception>
        private void CancelContest(Contest contest)
        {
            if (contest == null) throw new ArgumentNullException(nameof(contest));
            contest.Cancel();
            _dataManager.NotifyChange();
        }

        /// <summary>
        /// Finalizes a contest, computing final results and declaring winners.
        /// </summary>
        /// <param name="contest">The contest to finalize.</param>
        private void FinalizeContest(Contest contest)
        {
            _dataManager.FinalizeContest(contest);
        }

        /// <summary>
        /// Registers the selected creature for the selected contest.
        /// Validates selections and handles registration errors gracefully.
        /// </summary>
        private void RegisterSelectedCreatureForContest()
        {
            ContestRegMessage = string.Empty;

            if (SelectedContestForManagement == null || SelectedCreatureToRegister == null)
            {
                ContestRegMessage = "Please select both a contest and a creature.";
                return;
            }

            try
            {
                SelectedContestForManagement.RegisterCreature(SelectedCreatureToRegister);
                ContestRegMessage = $"Registered {SelectedCreatureToRegister.Name} for {SelectedContestForManagement.Name}.";
                _dataManager.NotifyChange();
            }
            catch (Exception ex)
            {
                ContestRegMessage = $"Register failed: {ex.Message}";
            }
        }
        
        /// <summary>
        /// Unregisters the selected creature from the selected contest.
        /// Validates selections before performing the operation.
        /// </summary>
        private void UnregisterSelectedCreatureFromContest()
        {
            ContestRegMessage = string.Empty;

            if (SelectedContestForManagement == null || SelectedCreatureToRegister == null)
            {
                ContestRegMessage = "Please select both a contest and a creature.";
                return;
            }

            SelectedContestForManagement.UnregisterCreature(SelectedCreatureToRegister);
            ContestRegMessage = $"Unregistered {SelectedCreatureToRegister.Name} from {SelectedContestForManagement.Name}.";
            _dataManager.NotifyChange();
        }

        /// <summary>
        /// Rebuilds the voting ratings collection based on the selected contest's criteria.
        /// Initializes each rating with a default score of 5.
        /// </summary>
        private void RebuildVotingRatings()
        {
            VotingRatings.Clear();
            VoteMessage = string.Empty;

            if (SelectedVotingContest == null)
                return;

            foreach (var criterion in SelectedVotingContest.Criteria)
                VotingRatings.Add(new RatingEntry(criterion, 5));
        }
        
        /// <summary>
        /// Gets a value indicating whether a vote can be submitted.
        /// Requires a selected contest, selected creature, and logged-in user.
        /// </summary>
        public bool CanSubmitVote =>
            SelectedVotingContest != null &&
            SelectedVotingCreature != null &&
            CurrentUser != null;

        /// <summary>
        /// Submits a vote for the selected creature in the selected contest.
        /// Validates that users cannot vote for their own creatures.
        /// </summary>
        private void SubmitVote()
        {
            VoteMessage = string.Empty;

            if (!CanSubmitVote ||
                SelectedVotingCreature == null ||
                SelectedVotingContest == null ||
                CurrentUser == null)
                return;

            if (SelectedVotingCreature.Owner == CurrentUser)
            {
                VoteMessage = "Cannot vote for your own creature.";
                return;
            }

            var ratings = VotingRatings.ToDictionary(
                r => r.Criterion,
                r => r.Score);

            try
            {
                var vote = new Vote(SelectedVotingCreature, CurrentUser, ratings);
                _dataManager.CastVote(SelectedVotingContest, vote);
                VoteMessage = "Vote submitted successfully!";
            }
            catch (Exception ex)
            {
                VoteMessage = $"Vote failed: {ex.Message}";
            }
        }

        /// <summary>
        /// Computes and displays results for the selected contest.
        /// Clears previous results before computing new ones.
        /// </summary>
        private void ComputeResults()
        {
            CurrentResults.Clear();
            if (SelectedContestForResults == null)
                return;

            var results = _dataManager.FinalizeContest(SelectedContestForResults);
            foreach (var (creature, avgScore) in results)
                CurrentResults.Add(new ContestResult(creature, avgScore));
        }
        
        /// <summary>
        /// Approves a pending creature, making it publicly visible.
        /// Only organizers should have access to this functionality.
        /// </summary>
        /// <param name="creature">The creature to approve.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="creature"/> is null.</exception>
        private void ApproveCreature(Creature creature)
        {
            if (creature == null) throw new ArgumentNullException(nameof(creature));
            creature.Approve();          // sets Status = Approved / IsApproved = true
            _dataManager.NotifyChange();  // RefreshEverything will update lists
        }
    }
}