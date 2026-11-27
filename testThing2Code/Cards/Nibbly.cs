using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using testThing2.testThing2Code.Cards;

namespace testThing2.testThing2Code.Cards;


[Pool(typeof(ColorlessCardPool))]
public class Nibbly() : testThing2Card(0,
    CardType.Skill, CardRarity.Ancient,
    TargetType.AnyEnemy)
{
    
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            return (IEnumerable<CardKeyword>) new List<CardKeyword>([CardKeyword.Innate, CardKeyword.Eternal, CardKeyword.Retain, CardKeyword.Exhaust]);
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            return (IEnumerable<DynamicVar>) new List<DynamicVar>([(DynamicVar) new IntVar("Threshold", 50M), new PowerVar<DoomPower>(999M), new MaxHpVar(4M)]);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull((object) cardPlay.Target, "cardPlay.Target");
        if (!cardPlay.Target.IsAlive || cardPlay.Target.CurrentHp > DynamicVars["Threshold"].IntValue)
            return;
        
        await DoomPower.DoomKill([cardPlay.Target]);
        await CreatureCmd.GainMaxHp(Owner.Creature, (Decimal) DynamicVars.MaxHp.IntValue);
        
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Threshold"].UpgradeValueBy(5M);
        DynamicVars.MaxHp.UpgradeValueBy(1M);
    }
}