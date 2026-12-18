using RimWorld;
using Verse;

namespace AR_PawnShields;

/// <summary>
///     Convenience class for getting Defs.
/// </summary>
public static class ShieldStatsDefOf
{
    /// <summary>
    ///     Shield stat category.
    /// </summary>
    public static StatCategoryDef Shield;

    /// <summary>
    ///     Base melee block chance for shields.
    /// </summary>
    public static StatDef Shield_BaseMeleeBlockChance;

    /// <summary>
    ///     Base ranged block chance for shields.
    /// </summary>
    public static StatDef Shield_BaseRangedBlockChance;

    /// <summary>
    ///     Damage absorbtion factor for shields.
    /// </summary>
    public static StatDef Shield_DamageAbsorbed;

    /// <summary>
    ///     Melee shield block chance base from pawn.
    /// </summary>
    public static StatDef MeleeShieldBlockChance;

    /// <summary>
    ///     Ranged shield block chance base from pawn.
    /// </summary>
    public static StatDef RangedShieldBlockChance;

    static ShieldStatsDefOf()
    {
        Shield = DefDatabase<StatCategoryDef>.GetNamed("LotRM_Shield");
        Shield_BaseMeleeBlockChance = DefDatabase<StatDef>.GetNamed("LotRM_Shield_BaseMeleeBlockChance");
        Shield_BaseRangedBlockChance = DefDatabase<StatDef>.GetNamed("LotRM_Shield_BaseRangedBlockChance");
        Shield_DamageAbsorbed = DefDatabase<StatDef>.GetNamed("LotRM_Shield_DamageAbsorbed");
        MeleeShieldBlockChance = DefDatabase<StatDef>.GetNamed("LotRM_MeleeShieldBlockChance");
        RangedShieldBlockChance = DefDatabase<StatDef>.GetNamed("LotRM_RangedShieldBlockChance");
    }
}