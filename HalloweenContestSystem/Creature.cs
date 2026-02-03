using System.ComponentModel;
using System.Runtime.CompilerServices;
using System;

namespace HalloweenContestSystem;

/// <summary>
/// Base class for creatures.
/// </summary>
public abstract class Creature : INotifyPropertyChanged
{
    private string _name = string.Empty;

    /// <summary>
    /// Creature's name.
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Creature's owner.
    /// </summary>
    public User Owner { get; }

    private CreatureStatus _status = CreatureStatus.Pending;

    /// <summary>
    /// Creature's approval status.
    /// </summary>
    public CreatureStatus Status
    {
        get => _status;
        private set
        {
            if (_status != value)
            {
                _status = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Whether creature is immutable.
    /// </summary>
    public bool IsImmutable { get; set; }

    /// <summary>
    /// Whether creature is editable.
    /// </summary>
    public bool IsEditable => !IsImmutable;

    /// <summary>
    /// Property changed event.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Performance text for binding.
    /// </summary>
    public string PerformText => Perform();
    
    /// <summary>
    /// Laugh text for binding.
    /// </summary>
    public string LaughText => Laugh();

    /// <summary>
    /// Initializes a new creature.
    /// </summary>
    /// <param name="name">Creature name.</param>
    /// <param name="owner">Creature owner.</param>
    protected Creature(string name, User owner)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    /// <summary>
    /// Returns creature's laugh.
    /// </summary>
    /// <returns>Laugh sound.</returns>
    public abstract string Laugh();

    /// <summary>
    /// Performs creature's special action.
    /// </summary>
    /// <returns>Performance description.</returns>
    public abstract string Perform();

    /// <summary>
    /// Approves the creature.
    /// </summary>
    public void Approve() => Status = CreatureStatus.Approved;

    /// <summary>
    /// Makes creature immutable.
    /// </summary>
    public void MakeImmutable() => IsImmutable = true;
    
    /// <summary>
    /// Makes creature mutable.
    /// </summary>
    public void MakeMutable() => IsImmutable = false;

    /// <summary>
    /// Raises property changed event.
    /// </summary>
    /// <param name="propertyName">Property name.</param>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

/// <summary>
/// Creature approval status.
/// </summary>
public enum CreatureStatus
{
    /// <summary>
    /// Creature is pending approval.
    /// </summary>
    Pending,
    
    /// <summary>
    /// Creature is approved and visible.
    /// </summary>
    Approved
}