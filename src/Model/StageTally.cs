namespace MelvorMods.CombatSimulator2.Model;

/// <summary>
/// Aggregated statistics for one dungeon stage.
/// Contains only fights belonging to completed trials.
/// </summary>
public sealed class StageTally
{
    public int Reached { get; set; }
    public int Deaths { get; set; }
    public int RanOver { get; set; }

    public double GameSeconds { get; set; }
    public long DamageTaken { get; set; }

    public long? MaxHit { get; set; }
    public long? MinHp { get; set; }

    public SortedDictionary<string, int> Enemies { get; set; } = new(StringComparer.Ordinal);

    // Older fight records may not contain attack statistics.
    public int CountedFights { get; set; }

    public long Attacks { get; set; }
    public long Hits { get; set; }
    public long DamageDealt { get; set; }
    public long EnemyAttacks { get; set; }
    public long EnemyHits { get; set; }

    internal StageTally Copy()
    {
        var copy = (StageTally)MemberwiseClone();

        copy.Enemies = new SortedDictionary<string, int>(Enemies, StringComparer.Ordinal);

        return copy;
    }

    public void Add(FightRecord fight)
    {
        ArgumentNullException.ThrowIfNull(fight);

        Reached++;
        GameSeconds += fight.GameSeconds;
        DamageTaken += fight.DamageTaken;

        Enemies[fight.Enemy] = Enemies.GetValueOrDefault(fight.Enemy) + 1;

        if (fight.Outcome == FightOutcome.Death)
            Deaths++;

        if (fight.Outcome == FightOutcome.RanOver)
            RanOver++;

        if (fight.MaxHit is { } maxHit)
            MaxHit = Math.Max(MaxHit ?? maxHit, maxHit);

        if (fight.Outcome == FightOutcome.Kill && fight.MinHp is { } minHp)
        {
            MinHp = Math.Min(MinHp ?? minHp, minHp);
        }

        if (fight.Attacks is { } attacks)
        {
            CountedFights++;

            Attacks += attacks;
            Hits += fight.Hits ?? 0;
            DamageDealt += fight.DamageDealt ?? 0;
            EnemyAttacks += fight.EnemyAttacks ?? 0;
            EnemyHits += fight.EnemyHits ?? 0;
        }
    }

    public StageRow ToRow(int stage)
    {
        if (Reached == 0)
            return new StageRow(stage, [], 0, null, null, 0, null, null);

        var enemies = Enemies
            .OrderByDescending(e => e.Value)
            .ThenBy(e => e.Key, StringComparer.Ordinal)
            .Select(e => (Enemy: e.Key, Count: e.Value))
            .ToList();

        StageCounts? counts =
            CountedFights == 0
                ? null
                : new StageCounts(
                    (double)Attacks / CountedFights,
                    (double)Hits / CountedFights,
                    (double)DamageDealt / CountedFights,
                    (double)EnemyAttacks / CountedFights,
                    (double)EnemyHits / CountedFights
                );

        return new StageRow(
            stage,
            enemies,
            Reached,
            GameSeconds / Reached,
            (double)DamageTaken / Reached,
            Deaths,
            MaxHit,
            MinHp,
            counts,
            RanOver
        );
    }
}
