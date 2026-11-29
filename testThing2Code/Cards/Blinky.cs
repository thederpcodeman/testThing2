using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using testThing2.testThing2Code.Cards;

namespace testThing2.testThing2Code.Cards;


[Pool(typeof(ColorlessCardPool))]
public class Blinky() : testThing2Card(0,
    CardType.Skill, CardRarity.Ancient,
    TargetType.None)
{
    
    private int _currentScry = 3;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Scry", 3M), new CardsVar(0)];
    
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
        await PerformScry(choiceContext, play);
        await PerformUpgrade();
        
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
    }

    private async Task PerformScry(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int amount = _currentScry;
        CardPile drawPile = PileType.Draw.GetPile(Owner);
        CardPile discardPile = PileType.Discard.GetPile(Owner);
        var combatState = Owner.Creature.CombatState;
        if (combatState == null)
            return;
        List<CardModel> list = drawPile.Cards.Take<CardModel>(amount).ToList<CardModel>();
        if (list.Count == 0)
            return;
        CardSelectorPrefs prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 0, list.Count);
        List<CardModel> cardsToDiscard = (await CardSelectCmd.FromSimpleGrid(choiceContext, (IReadOnlyList<CardModel>) list, Owner, prefs)).ToList<CardModel>();
        await CardCmd.Discard(choiceContext, cardsToDiscard);
        discardPile.InvokeContentsChanged();
    }

    private async Task PerformUpgrade()
    {
        if (!(DeckVersion is Blinky deckVersion))
            return;
        deckVersion.BuffFromPlay();
    }
    
    private void BuffFromPlay()
    {
        _currentScry++;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}
