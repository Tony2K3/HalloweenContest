using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
namespace HalloweenContestSystem
{
    /// <summary>
    /// Represents a contest.
    /// </summary>
    public class Contest : INotifyPropertyChanged
    {
        /// <summary>
        /// Contest name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Contest description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Contest criteria.
        /// </summary>
        public ObservableCollection<string> Criteria { get; } = new();

        private ContestStatus _status = ContestStatus.Created;
        
        /// <summary>
        /// Contest status.
        /// </summary>
        public ContestStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Registered creatures.
        /// </summary>
        public ObservableCollection<Creature> RegisteredCreatures { get; } = new();

        /// <summary>
        /// Contest votes.
        /// </summary>
        public ObservableCollection<Vote> Votes { get; } = new();

        /// <summary>
        /// Property changed event.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Registers a creature.
        /// </summary>
        /// <param name="c">Creature to register.</param>
        /// <exception cref="InvalidOperationException">Thrown if contest not open.</exception>
        public void RegisterCreature(Creature c)
        {
            if (Status != ContestStatus.Open) throw new InvalidOperationException("Contest not open");
            if (RegisteredCreatures.Contains(c)) return;
            RegisteredCreatures.Add(c);
            c.MakeImmutable();
            OnPropertyChanged(nameof(RegisteredCreatures));
        }

        /// <summary>
        /// Unregisters a creature.
        /// </summary>
        /// <param name="c">Creature to unregister.</param>
        public void UnregisterCreature(Creature c)
        {
            if (!RegisteredCreatures.Contains(c)) return;
            RegisteredCreatures.Remove(c);
            OnPropertyChanged(nameof(RegisteredCreatures));
            if (!DataManager.Instance.Contests.Any(contest => contest.RegisteredCreatures.Contains(c)))
            {
                c.MakeMutable(); 
            }
        }

        /// <summary>
        /// Opens the contest.
        /// </summary>
        public void Open() => Status = ContestStatus.Open;

        /// <summary>
        /// Closes the contest.
        /// </summary>
        public void Close() => Status = ContestStatus.Closed;

        /// <summary>
        /// Cancels the contest.
        /// </summary>
        public void Cancel() => Status = ContestStatus.Cancelled;

        /// <summary>
        /// Raises property changed event.
        /// </summary>
        /// <param name="name">Property name.</param>
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    
    /// <summary>
    /// Contest lifecycle status.
    /// </summary>
    public enum ContestStatus 
    { 
        /// <summary>
        /// Contest created.
        /// </summary>
        Created, 
        
        /// <summary>
        /// Contest open.
        /// </summary>
        Open, 
        
        /// <summary>
        /// Contest closed.
        /// </summary>
        Closed, 
        
        /// <summary>
        /// Contest cancelled.
        /// </summary>
        Cancelled 
    }
}