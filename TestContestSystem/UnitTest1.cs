using HalloweenContestSystem;
using HalloweenContestSystem.ViewModels;

namespace TestContestSystem
{
    /// <summary>
    /// Test fixture for testing Creature classes and their functionality.
    /// 
    /// </summary>
    [TestFixture]
    public class CreatureTests
    {
        private User _testUser;

        /// <summary>
        /// Setup method that runs before each test to initialize test data.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            _testUser = new User { Username = "testuser" };
        }
        
        /// <summary>
        /// Tests that Witch creature creation correctly sets all properties.
        /// </summary>
        [Test]
        public void Test1_Witch_CreationAndProperties()
        {
            var witch = new Witch("Morgana", _testUser);
            
            Assert.That(witch.Name, Is.EqualTo("Morgana"));
            Assert.That(witch.Owner, Is.EqualTo(_testUser));
            Assert.That(witch.Status, Is.EqualTo(CreatureStatus.Pending));
        }

        /// <summary>
        /// Tests that Witch's Perform and Laugh methods return correct strings.
        /// </summary>
        [Test]
        public void Test2_Witch_PerformAndLaugh()
        {
            var witch = new Witch("Morgana", _testUser);
            
            Assert.That(witch.Perform(), Is.EqualTo("Morgana showcases spectacular magical powers!"));
            Assert.That(witch.Laugh(), Is.EqualTo("Cackle!"));
        }

        /// <summary>
        /// Tests that Ghost creature creation and behavior methods work correctly.
        /// </summary>
        [Test]
        public void Test3_Ghost_CreationAndProperties()
        {
            var ghost = new Ghost("Casper", _testUser);
            
            Assert.That(ghost.Name, Is.EqualTo("Casper"));
            Assert.That(ghost.Perform(), Contains.Substring("supernatural"));
            Assert.That(ghost.Laugh(), Is.EqualTo("Wooo!"));
        }

        /// <summary>
        /// Tests that Skeleton creature creation and behavior methods work correctly.
        /// </summary>
        [Test]
        public void Test4_Skeleton_CreationAndProperties()
        {
            var skeleton = new Skeleton("Bones", _testUser);
            
            Assert.That(skeleton.Name, Is.EqualTo("Bones"));
            Assert.That(skeleton.Perform(), Contains.Substring("bone"));
            Assert.That(skeleton.Laugh(), Is.EqualTo("Rattle!"));
        }

        /// <summary>
        /// Tests that Approve() method changes creature status from Pending to Approved.
        /// </summary>
        [Test]
        public void Test5_Creature_ApproveChangesStatus()
        {
            var creature = new Witch("Test", _testUser);
            
            creature.Approve();
            
            Assert.That(creature.Status, Is.EqualTo(CreatureStatus.Approved));
        }

        /// <summary>
        /// Tests the immutable state management of creatures.
        /// </summary>
        [Test]
        public void Test6_Creature_ImmutableState()
        {
            var creature = new Witch("Test", _testUser);
            
            creature.MakeImmutable();
            Assert.That(creature.IsImmutable, Is.True);
            Assert.That(creature.IsEditable, Is.False);
            
            creature.MakeMutable();
            Assert.That(creature.IsImmutable, Is.False);
            Assert.That(creature.IsEditable, Is.True);
        }
    }

    /// <summary>
    /// Test fixture for testing CreatureFactory and DataManager classes.
    /// </summary>
    [TestFixture]
    public class FactoryAndDataTests
    {
        /// <summary>
        /// Tests that CreatureFactory creates correct creature types for valid inputs.
        /// </summary>
        [Test]
        public void Test7_CreatureFactory_ValidTypes()
        {
            var user = new User();
            
            Assert.That(CreatureFactory.Create("witch", "W1", user), Is.InstanceOf<Witch>());
            Assert.That(CreatureFactory.Create("ghost", "G1", user), Is.InstanceOf<Ghost>());
            Assert.That(CreatureFactory.Create("skeleton", "S1", user), Is.InstanceOf<Skeleton>());
        }

        /// <summary>
        /// Tests that CreatureFactory throws ArgumentException for invalid creature type.
        /// </summary>
        [Test]
        public void Test8_CreatureFactory_InvalidTypeThrows()
        {
            var user = new User();
            
            Assert.Throws<ArgumentException>(() => CreatureFactory.Create("dragon", "D1", user));
        }

        /// <summary>
        /// Tests that DataManager implements Singleton pattern correctly.
        /// </summary>
        [Test]
        public void Test9_DataManager_SingletonPattern()
        {
            var dm1 = DataManager.Instance;
            var dm2 = DataManager.Instance;
            
            Assert.That(dm1, Is.SameAs(dm2));
        }

        /// <summary>
        /// Tests that DataManager.RegisterUser successfully registers a new user.
        /// </summary>
        [Test]
        public void Test10_DataManager_RegisterUser()
        {
            var dm = DataManager.Instance;
            dm.Users.Clear();
            
            var user = dm.RegisterUser("John", "john@test.com", "john123", "pass");
            
            Assert.That(user, Is.Not.Null);
            Assert.That(user.Username, Is.EqualTo("john123"));
            Assert.That(dm.Users, Contains.Item(user));
        }

        /// <summary>
        /// Tests that DataManager returns null when registering duplicate username.
        /// </summary>
        [Test]
        public void Test11_DataManager_DuplicateUsernameReturnsNull()
        {
            var dm = DataManager.Instance;
            dm.Users.Clear();
            
            dm.RegisterUser("User1", "user1@test.com", "same", "pass1");
            var result = dm.RegisterUser("User2", "user2@test.com", "same", "pass2");
            
            Assert.That(result, Is.Null);
        }

        /// <summary>
        /// Tests that DataManager.Login returns correct user with valid credentials.
        /// </summary>
        [Test]
        public void Test12_DataManager_LoginValidUser()
        {
            var dm = DataManager.Instance;
            dm.Users.Clear();
            
            dm.RegisterUser("Test", "test@test.com", "loginuser", "mypass");
            var loggedIn = dm.Login("loginuser", "mypass");
            
            Assert.That(loggedIn, Is.Not.Null);
            Assert.That(loggedIn.Username, Is.EqualTo("loginuser"));
        }

        /// <summary>
        /// Tests that DataManager.Login returns null with invalid password.
        /// </summary>
        [Test]
        public void Test13_DataManager_LoginInvalidPassword()
        {
            var dm = DataManager.Instance;
            dm.Users.Clear();
            
            dm.RegisterUser("Test", "test@test.com", "testuser", "correct");
            var loggedIn = dm.Login("testuser", "wrong");
            
            Assert.That(loggedIn, Is.Null);
        }
    }

    /// <summary>
    /// Test fixture for testing Contest and Vote functionality.
    /// </summary>
    [TestFixture]
    public class ContestAndVoteTests
    {
        /// <summary>
        /// Tests that contest registration adds creature and makes it immutable.
        /// </summary>
        [Test]
        public void Test14_Contest_RegisterCreature()
        {
            var contest = new Contest { Status = ContestStatus.Open };
            var owner = new User();
            var creature = new Witch("Test", owner);
            
            contest.RegisterCreature(creature);
            
            Assert.That(contest.RegisteredCreatures, Contains.Item(creature));
            Assert.That(creature.IsImmutable, Is.True);
        }

        /// <summary>
        /// Tests that registering creature to non-open contest throws InvalidOperationException.
        /// </summary>
        [Test]
        public void Test15_Contest_RegisterWhenNotOpenThrows()
        {
            var contest = new Contest { Status = ContestStatus.Closed };
            var owner = new User();
            var creature = new Witch("Test", owner);
            
            Assert.Throws<InvalidOperationException>(() => contest.RegisterCreature(creature));
        }

        /// <summary>
        /// Tests Vote creation with multiple criteria and total score calculation.
        /// </summary>
        [Test]
        public void Test16_Vote_CreationAndProperties()
        {
            var owner = new User { Username = "owner" };
            var voter = new User { Username = "voter" };
            var creature = new Witch("Test", owner);
            var ratings = new Dictionary<string, int> { { "Scary", 8 }, { "Funny", 6 } };
            
            var vote = new Vote(creature, voter, ratings);
            
            Assert.That(vote.Creature, Is.EqualTo(creature));
            Assert.That(vote.Voter, Is.EqualTo(voter));
            Assert.That(vote.TotalScore, Is.EqualTo(14));
        }

        /// <summary>
        /// Tests that user cannot vote for their own creature.
        /// </summary>
        [Test]
        public void Test17_Vote_CannotVoteForOwnCreature()
        {
            var owner = new User { Username = "owner" };
            var creature = new Witch("Test", owner);
            var ratings = new Dictionary<string, int> { { "Scary", 8 } };
    
            // This should avoid the warning
            Assert.Throws<InvalidOperationException>(delegate
            {
                _ = new Vote(creature, owner, ratings);
            });
        }

        /// <summary>
        /// Tests that vote ratings are clamped to valid range (1-10).
        /// </summary>
        [Test]
        public void Test18_Vote_RatingClamping()
        {
            var owner = new User { Username = "owner" };
            var voter = new User { Username = "voter" };
            var creature = new Witch("Test", owner);
            var ratings = new Dictionary<string, int> { { "Scary", 15 }, { "Funny", -5 } };
            
            var vote = new Vote(creature, voter, ratings);
            
            Assert.That(vote.Ratings["Scary"], Is.EqualTo(10)); // Clamped to max
            Assert.That(vote.Ratings["Funny"], Is.EqualTo(1));  // Clamped to min
        }
        
        /// <summary>
        /// Tests that DataManager accepts empty username (identifies validation gap).
        /// </summary>
        [Test]
        public void Test19_DataManager_RegisterWithEmptyUsername()
        {
            var dm = DataManager.Instance;
            dm.Users.Clear();
    
            var user = dm.RegisterUser("Name", "email@test.com", "", "password");
    
            Assert.That(user, Is.Not.Null); // Identifies potential validation requirement
        }

        /// <summary>
        /// Tests that unregistering non-registered creature does nothing gracefully.
        /// </summary>
        [Test]
        public void Test20_Contest_UnregisterNonRegisteredCreature()
        {
            var contest = new Contest { Status = ContestStatus.Open };
            var owner = new User();
            var creature = new Witch("Test", owner);
            var initialCount = contest.RegisteredCreatures.Count;
    
            // Should not throw, just do nothing
            contest.UnregisterCreature(creature);
    
            Assert.That(contest.RegisteredCreatures.Count, Is.EqualTo(initialCount));
        }

        /// <summary>
        /// Tests that ViewModel prevents creature creation when user is not logged in.
        /// </summary>
        [Test]
        public void Test21_ViewModel_CannotCreateCreatureWhenNotLoggedIn()
        {
            var vm = new MainWindowViewModel(new DummyAuthService());
            vm.CurrentUser = null;
            vm.CreatureName = "Test Creature";
    
            Assert.That(vm.CanCreateCreature, Is.False);
        }
    }
}