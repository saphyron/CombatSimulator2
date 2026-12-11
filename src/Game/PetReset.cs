using GamesByMalcs.Melvor2.Components.Pets;
using MelvorGame = GamesByMalcs.Melvor2.Game;

namespace MelvorMods.CombatSimulator2.Game;

/// <summary>
/// Restores trigger-based pet state after a simulated fight.
/// Preserves the prepared setup's pet modifier choices.
/// </summary>
internal sealed class PetReset
{
    private sealed record PetState(ActivePet Active, bool Unlocked, bool HasBonus, bool? TriggerEnabled);

    private sealed record ComponentState(int UnlockedCount, List<PetState> Pets);

    private readonly MelvorGame _game;

    private readonly Dictionary<PetsComponent, ComponentState> _states = [];

    public PetReset(MelvorGame game)
    {
        _game = game;

        foreach (
            var component in game
                .Entities.GetAllObjects()
                .SelectMany(entity => entity.Components.Values)
                .OfType<PetsComponent>()
        )
        {
            var pets = component
                .ActivePets.Values.Select(active => new PetState(
                    active,
                    active.IsUnlocked,
                    PetChange.Has(game, active.Pet),
                    active.Pet.Trigger?.Enabled
                ))
                .ToList();

            _states.Add(component, new ComponentState(component.UnlockedPetCount, pets));
        }
    }

    public void Restore(PetsComponent component)
    {
        if (!_states.TryGetValue(component, out var state))
            return;

        foreach (var saved in state.Pets)
        {
            var active = saved.Active;
            var pet = active.Pet;

            // Goal-based pets need separate lifecycle restoration.
            if (pet.Goal != null || pet.Trigger == null)
                continue;

            if (!saved.Unlocked && active.IsUnlocked)
            {
                if (!saved.HasBonus && PetChange.Has(_game, pet) && pet.Bonuses != null)
                {
                    _game.Modifiers.Remove(pet, pet.Bonuses);
                }

                active._isUnlocked = false;

                if (saved.TriggerEnabled is { } enabled)
                    pet.Trigger.Enabled = enabled;
            }
        }

        // Restore the count only when all unlock states match.
        if (state.Pets.All(p => p.Active.IsUnlocked == p.Unlocked))
            component.UnlockedPetCount = state.UnlockedCount;
    }
}
