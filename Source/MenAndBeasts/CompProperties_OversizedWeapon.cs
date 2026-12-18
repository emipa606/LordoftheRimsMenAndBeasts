using UnityEngine;
using Verse;

namespace MenAndBeasts;

public class CompProperties_OversizedWeapon : CompProperties
{
    public float angleAdjustmentEast;
    public float angleAdjustmentWest;
    public Vector3 eastOffset;
    public Vector3 northOffset;
    public Vector3 southOffset;
    public bool verticalFlipNorth;
    public Vector3 westOffset;

    public CompProperties_OversizedWeapon()
    {
        compClass = typeof(CompOversizedWeapon);
    }

    public Vector3 OffsetFromRotation(Rot4 rotation)
    {
        if (rotation == Rot4.North)
        {
            return northOffset;
        }

        if (rotation == Rot4.East)
        {
            return eastOffset;
        }

        return rotation == Rot4.West ? westOffset : southOffset;
    }

    public float AngleFromRotation(Rot4 rotation)
    {
        if (rotation == Rot4.East)
        {
            return angleAdjustmentEast;
        }

        return rotation == Rot4.West ? angleAdjustmentWest : 0f;
    }
}