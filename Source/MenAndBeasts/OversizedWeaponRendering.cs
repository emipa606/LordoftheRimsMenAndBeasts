using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MenAndBeasts;

[StaticConstructorOnStartup]
internal static class OversizedWeaponRendering
{
    static OversizedWeaponRendering()
    {
        new Harmony("MenAndBeasts.OversizedWeapon").Patch(
            AccessTools.Method(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAiming)),
            new HarmonyMethod(typeof(OversizedWeaponRendering), nameof(DrawEquipmentAiming)));
    }

    private static bool DrawEquipmentAiming(Thing eq, Vector3 drawLoc, float aimAngle)
    {
        var comp = eq.TryGetComp<CompOversizedWeapon>();
        if (comp == null || eq.ParentHolder is not Pawn_EquipmentTracker equipment || equipment.pawn == null)
        {
            return true;
        }

        var pawn = equipment.pawn;
        var angle = aimAngle - 90f;
        var mesh = MeshPool.plane10;
        switch (aimAngle)
        {
            case > 20f and < 160f:
                angle += eq.def.equippedAngleOffset;
                break;
            case > 200f and < 340f:
                mesh = MeshPool.plane10Flip;
                angle -= 180f + eq.def.equippedAngleOffset;
                break;
            default:
                angle += eq.def.equippedAngleOffset;
                break;
        }

        if (!pawn.IsFighting())
        {
            if (comp.Props.verticalFlipNorth && pawn.Rotation == Rot4.North)
            {
                angle += 180f;
            }

            angle += comp.Props.AngleFromRotation(pawn.Rotation);
        }

        angle %= 360f;
        var equippable = eq.TryGetComp<CompEquippable>();
        if (equippable != null)
        {
            EquipmentUtility.Recoil(eq.def, EquipmentUtility.GetRecoilVerb(equippable.AllVerbs),
                out var drawOffset, out var angleOffset, aimAngle);
            drawLoc += drawOffset;
            angle += angleOffset;
        }

        var graphic = eq.Graphic;
        var material = graphic is Graphic_StackCount stackGraphic
            ? stackGraphic.SubGraphicForStackCount(1, eq.def).MatSingleFor(eq)
            : graphic.MatSingleFor(eq);
        var size = new Vector3(graphic.drawSize.x, 0f, graphic.drawSize.y);
        var matrix = Matrix4x4.TRS(drawLoc + comp.Props.OffsetFromRotation(pawn.Rotation),
            Quaternion.AngleAxis(angle, Vector3.up), size);
        Graphics.DrawMesh(mesh, matrix, material, 0);
        return false;
    }
}