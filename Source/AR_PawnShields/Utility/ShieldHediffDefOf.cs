using Verse;

namespace AR_PawnShields;

/// <summary>
///     Convenience class for getting Defs.
/// </summary>
public static class ShieldHediffDefOf
{
    /// <summary>
    ///     Represents how fatiguing blocking with a shield has been.
    /// </summary>
    public static HediffDef ShieldFatigue;

    static ShieldHediffDefOf()
    {
        ShieldFatigue = DefDatabase<HediffDef>.GetNamed("LotRM_ShieldFatigue");
    }
}