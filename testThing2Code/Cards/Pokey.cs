using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using testThing2.testThing2Code.Cards;
using testThing2.testThing2Code.Powers;

namespace testThing2.testThing2Code.Cards;


[Pool(typeof(ColorlessCardPool))]
public class Pokey() : testThing2Card(0,
    CardType.Skill, CardRarity.Ancient,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PokeySilence>(20M)];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            return (IEnumerable<CardKeyword>) new List<CardKeyword>([CardKeyword.Innate, CardKeyword.Eternal, CardKeyword.Retain, CardKeyword.Exhaust]);
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState == null)
        {
            return;
        }
        foreach (var creature in CombatState.Creatures)
        {
            if (creature.IsHittable && creature != Owner.Creature)
            {
                await PowerCmd.Apply<PokeySilence>(choiceContext, creature, DynamicVars.Power<PokeySilence>().IntValue, Owner.Creature, (CardModel) this);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<PokeySilence>().UpgradeValueBy(5M);
    }
}