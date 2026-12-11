using GamesByMalcs.Melvor2.Components.Prayers;

namespace MelvorMods.CombatSimulator2.Game;

/// <summary>
/// Clears a prayer component's runtime state before restoring
/// its saved state. Used exclusively on simulation copies.
/// </summary>
internal static class PrayerReset
{
    public static void Empty(PrayerComponent prayers)
    {
        foreach (var slot in prayers.ActiveSlots.Values)
        {
            // DeselectPrayer alone does not deactivate
            // a buffered prayer.
            if (slot.Activated != null)
                slot.DeactivatePrayer();

            slot.DeselectPrayer();
        }

        prayers._selectedPrayers.Clear();
        prayers.InternalActivatedPrayers.Clear();

        prayers.Loadouts.Clear();
        prayers.FavouritePrayers.Clear();
        prayers.HiddenPrayers.Clear();
    }

    public static void Restore(PrayerComponent prayers)
    {
        prayers.OnSaveLoaded();
    }
}
