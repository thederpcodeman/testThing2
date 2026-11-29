using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using testThing2.testThing2Code.Powers;

namespace testThing2.testThing2Code.Powers;

public class WigglyDoll() : testThing2Power
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner.Player != null)
        {
            room.AddExtraReward(Owner.Player, (Reward) new GoldReward(this.Amount, Owner.Player));
            room.AddExtraReward(Owner.Player, new CardReward(CardCreationOptions.ForNonCombatWithUniformOdds([Owner.Player.Character.CardPool, ModelDb.CardPool<ColorlessCardPool>()], (Func<CardModel, Boolean>) (c => (c.Rarity == CardRarity.Common || c.Rarity == CardRarity.Uncommon || c.Rarity == CardRarity.Rare))), 1, Owner.Player));
        }
        return Task.CompletedTask;
    }

    
}