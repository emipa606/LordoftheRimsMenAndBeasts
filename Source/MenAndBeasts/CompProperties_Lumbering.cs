using System.Collections.Generic;
using Verse;

namespace MenAndBeasts;

public class CompProperties_Lumbering : CompProperties
{
    public float secondsBetweenSteps;
    public float secondsPerStep;
    public SoundDef sound;

    public CompProperties_Lumbering()
    {
        compClass = typeof(CompLumbering);
    }

    public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
    {
        foreach (var error in base.ConfigErrors(parentDef))
        {
            yield return error;
        }

        if (secondsBetweenSteps <= 0f || secondsPerStep <= 0f)
        {
            yield return "Lumbering step intervals must be greater than zero.";
        }
    }
}