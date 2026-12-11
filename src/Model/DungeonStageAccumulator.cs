namespace MelvorMods.CombatSimulator2.Model;

/// <summary>
/// Collects dungeon fights and commits their statistics only
/// when the containing trial has ended.
/// </summary>
internal sealed class DungeonStageAccumulator
{
    private readonly List<FightRecord> _pending = [];

    public SortedDictionary<int, StageTally> Tallies { get; } = [];

    public void Record(FightRecord fight)
    {
        ArgumentNullException.ThrowIfNull(fight);

        _pending.Add(fight);
    }

    public void CompleteTrial()
    {
        foreach (var fight in _pending)
        {
            if (!Tallies.TryGetValue(fight.Stage, out var tally))
            {
                tally = new StageTally();
                Tallies.Add(fight.Stage, tally);
            }

            tally.Add(fight);
        }

        _pending.Clear();
    }

    public SortedDictionary<int, StageTally> Snapshot()
    {
        var snapshot = new SortedDictionary<int, StageTally>();

        foreach (var (stage, tally) in Tallies)
            snapshot.Add(stage, tally.Copy());

        return snapshot;
    }

    public void DiscardTrial()
    {
        _pending.Clear();
    }
}
