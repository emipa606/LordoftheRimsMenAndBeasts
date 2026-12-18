using Verse;
using Verse.Sound;

namespace MenAndBeasts;

public class CompLumbering : ThingComp
{
    private int ticksToCycle = -1;

    private CompProperties_Lumbering Props => (CompProperties_Lumbering)props;

    public override void CompTick()
    {
        if (parent is not Pawn pawn || Props.secondsPerStep <= 0f || Props.secondsBetweenSteps <= 0f ||
            Find.TickManager.TicksGame <= ticksToCycle || !(pawn.pather?.MovingNow ?? false))
        {
            return;
        }

        ticksToCycle = Find.TickManager.TicksGame + Props.secondsPerStep.SecondsToTicks();
        Props.sound?.PlayOneShot(SoundInfo.InMap(pawn));
        pawn.stances.stagger.StaggerFor(Props.secondsBetweenSteps.SecondsToTicks());
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref ticksToCycle, nameof(ticksToCycle), -1);
    }
}