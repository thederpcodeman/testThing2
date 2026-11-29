using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models.Powers;
using testThing2.testThing2Code.Powers;

namespace testThing2.testThing2Code.Powers;

public class Timeloop() : testThing2Power
{
    public override PowerType Type =>
        PowerType.None;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner) && Owner.Player != null)
        {
            if (Owner.HasPower<TimeLeft>())
            {
                PowerCmd.Remove<TimeLeft>(Owner);
            }
            else
            {
                PlayerCmd.EndTurn(Owner.Player, false);
            }
            
        }
        return Task.CompletedTask;
    }
}