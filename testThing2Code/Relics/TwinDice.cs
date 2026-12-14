using System.Collections;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using testThing2.testThing2Code.Powers;
using testThing2.testThing2Code.Relics;

namespace testThing2.testThing2Code.Relics;

[Pool(typeof(EventRelicPool))]
public class TwinDice() : testThing2Relic
{
    public override List<(string, string)> Localization => new PowerLoc(
        "The Twin Dice",
        "Roll the Dice for a [gold]boon[/gold] and a [purple]bane[/purple] each turn. Reroll on doubles.",
        "Roll the Dice for a [gold]boon[/gold] and a [purple]bane[/purple] each turn. Reroll on doubles.");
    
    public override RelicRarity Rarity =>
        RelicRarity.Ancient; 
    
    
    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
        {
            return;
        }
        

        List<int> gold = new List<int>();
        gold.Add(1);
        gold.Add(2);
        gold.Add(3);
        gold.Add(4);
        gold.Add(5);
        gold.Add(6);
        gold.Add(7);
        gold.Add(8);
        gold.Add(9);
        gold.Add(10);
        
        List<int> cursed = new List<int>();
        cursed.Add(1);
        cursed.Add(2);
        cursed.Add(3);
        cursed.Add(4);
        cursed.Add(5);
        cursed.Add(6);
        cursed.Add(7);
        cursed.Add(8);
        cursed.Add(9);
        cursed.Add(10);
        
        int goldRoll =  gold[Owner.PlayerRng.Transformations.NextInt(gold.Count)];
        gold.Remove(goldRoll);
        int cursedRoll =  cursed[Owner.PlayerRng.Transformations.NextInt(cursed.Count)];
        cursed.Remove(cursedRoll);
        
        await TriggerRoll(choiceContext, goldRoll, cursedRoll);

        if (goldRoll == cursedRoll)
        {
            Flash();
            await PowerCmd.Apply<Doubles>(choiceContext, Owner.Creature, 1M, null, null);
            
            goldRoll =  gold[Owner.PlayerRng.Transformations.NextInt(gold.Count)];
            cursedRoll =  cursed[Owner.PlayerRng.Transformations.NextInt(cursed.Count)];
        
            await TriggerRoll(choiceContext, goldRoll, cursedRoll);
        }
        



    }

    public async Task TriggerRoll(PlayerChoiceContext choiceContext, int goldRoll, int cursedRoll)
    {
        switch (goldRoll)
        {
            case 1:
                Flash();
                await PowerCmd.Apply<Gold1>(choiceContext, Owner.Creature, 1M, null, null);
                
                BlockVar block = new BlockVar(10, ValueProp.Move);
                await CreatureCmd.GainBlock(Owner.Creature, block, null, false);
                
                break;
            case 2:
                Flash();
                await PowerCmd.Apply<Gold2>(choiceContext, Owner.Creature, 1M, null, null);
                
                await CardPileCmd.AddToCombatAndPreview<Shiv>(Owner.Creature, PileType.Hand, 1, Owner);
                
                break;
            case 3:
                Flash();
                await PowerCmd.Apply<Gold3>(choiceContext, Owner.Creature, 1M, null, null);
                
                List<CardModel> list = CardFactory.GetDistinctForCombat(Owner, ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint), 1, Owner.RunState.Rng.CombatCardGeneration).ToList<CardModel>();
                CardCmd.Upgrade(list[0]);
                await CardPileCmd.AddGeneratedCardsToCombat((IEnumerable<CardModel>) list, PileType.Hand, Owner);
                
                break;
            case 4:
                Flash();
                await PowerCmd.Apply<Gold4>(choiceContext, Owner.Creature, 1M, null, null);

                AddRandomTarotCardToDrawPile();
                
                break;
            case 5:
                Flash();
                await PowerCmd.Apply<Gold5>(choiceContext, Owner.Creature, 1M, null, null);
                
                var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, 2);
                var selected = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, c => c.IsUpgradable, this));
                foreach (var card in selected)
                {
                    CardCmd.Upgrade(card);
                }
                
                break;
            case 6:
                Flash();
                await PowerCmd.Apply<Gold6>(choiceContext, Owner.Creature, 1M, null, null);

                await AddReplayToACard();
                
                break;
            case 7:
                Flash();
                await PowerCmd.Apply<Gold7>(choiceContext, Owner.Creature, 1M, null, null);
                
                await PowerCmd.Apply<StrengthPower>(choiceContext, this.Owner.Creature, 1.0m, this.Owner.Creature, null, false);
                
                break;
            case 8:
                Flash();
                await PowerCmd.Apply<Gold8>(choiceContext, Owner.Creature, 1M, null, null);
                
                await PowerCmd.Apply<DexterityPower>(choiceContext, this.Owner.Creature, 1.0m, this.Owner.Creature, null, false);
                
                break;
            case 9:
                Flash();
                await PowerCmd.Apply<Gold9>(choiceContext, Owner.Creature, 1M, null, null);
                
                await CardPileCmd.Draw(choiceContext, 1, Owner);
                
                break;
            case 10:
                Flash();
                await PowerCmd.Apply<Gold10>(choiceContext, Owner.Creature, 1M, null, null);
                
                await PlayerCmd.GainEnergy(1, Owner);
                
                break;
        }
        
        switch (cursedRoll)
        {
            case 1:
                Flash();
                await PowerCmd.Apply<Cursed1>(choiceContext, Owner.Creature, 1M, null, null);
                
                // Effect is part of the power it grants
                
                break;
            case 2:
                Flash();
                await PowerCmd.Apply<Cursed2>(choiceContext, Owner.Creature, 1M, null, null);
                
                // Effect is part of the power it grants
                
                break;
            case 3:
                Flash();
                await PowerCmd.Apply<Cursed3>(choiceContext, Owner.Creature, 1M, null, null);
                
                // Effect is part of the power it grants
                
                break;
            case 4:
                Flash();
                await PowerCmd.Apply<Cursed4>(choiceContext, Owner.Creature, 1M, null, null);
                
                await CardPileCmd.AddToCombatAndPreview<Sadness>(Owner.Creature, PileType.Hand, 1, Owner);
                
                break;
            case 5:
                Flash();
                await PowerCmd.Apply<Cursed5>(choiceContext, Owner.Creature, 1M, null, null);
                
                await CardPileCmd.AddToCombatAndPreview<Soot>(Owner.Creature, PileType.Discard, 1, Owner);
                
                break;
            case 6:
                Flash();
                await PowerCmd.Apply<Cursed6>(choiceContext, Owner.Creature, 1M, null, null);
                
                await CardPileCmd.AddToCombatAndPreview<Slimed>(Owner.Creature, PileType.Draw, 1, Owner);
                
                break;
            case 7:
                Flash();
                await PowerCmd.Apply<Cursed7>(choiceContext, Owner.Creature, 1M, null, null);
                
                await CardPileCmd.AddToCombatAndPreview<Dazed>(Owner.Creature, PileType.Draw, 1, Owner);
                
                break;
            case 8:
                Flash();
                await PowerCmd.Apply<Cursed8>(choiceContext, Owner.Creature, 1M, null, null);
                
                await PowerCmd.Apply<OblivionPower>(choiceContext, Owner.Creature, 1M, Owner.Creature, null);
                
                break;
            case 9:
                Flash();
                await PowerCmd.Apply<Cursed9>(choiceContext, Owner.Creature, 1M, null, null);
                
                await PowerCmd.Apply<DisintegrationPower>(choiceContext, Owner.Creature, 1M, null, null);
                
                break;
            case 10:
                Flash();
                await PowerCmd.Apply<Cursed10>(choiceContext, Owner.Creature, 1M, null, null);
                
                Rng combatCardSelection = this.Owner.RunState.Rng.CombatCardSelection;
                IReadOnlyList<CardModel> cards = PileType.Hand.GetPile(this.Owner).Cards;
                List<CardModel> list = cards.Where<CardModel>((Func<CardModel, bool>) (c => c.EnergyCost.GetWithModifiers(CostModifiers.None) > 0 || c.BaseStarCost > 0)).ToList<CardModel>();
                var card = list[combatCardSelection.NextInt(list.Count)];
                card.EnergyCost.SetThisCombat(card.EnergyCost.GetWithModifiers(CostModifiers.None) + 2);
                
                break;
        }
    }

    public async Task AddReplayToACard()
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        List<CardModel> list1 = PileType.Draw.GetPile(Owner).Cards.ToList<CardModel>();
        if (list1.Count == 0)
            return;
        List<CardModel> list2 = list1.Where<CardModel>((Func<CardModel, bool>) (c =>
        {
            bool flag1 = !c.Keywords.Contains(CardKeyword.Unplayable);
            if (flag1)
            {
                bool flag2;
                switch (c.Type)
                {
                    case CardType.Curse:
                    case CardType.Quest:
                        flag2 = true;
                        break;
                    default:
                        flag2 = false;
                        break;
                }
                flag1 = !flag2;
            }
            return flag1;
        })).ToList<CardModel>();
        List<CardModel> list3 = list2.Where<CardModel>((Func<CardModel, bool>) (c =>
        {
            bool flag;
            switch (c.Type)
            {
                case CardType.Attack:
                case CardType.Skill:
                case CardType.Power:
                    flag = true;
                    break;
                default:
                    flag = false;
                    break;
            }
            return flag;
        })).ToList<CardModel>();
        IEnumerable<CardModel> items = list3.Count == 0 ? (IEnumerable<CardModel>) list2 : (IEnumerable<CardModel>) list3;
        var card = Owner.RunState.Rng.CombatCardSelection.NextItem<CardModel>(items);
        if (card == null)
            return;
        card.BaseReplayCount += 1;
        CardCmd.Preview(card);
    }

    public async Task AddRandomTarotCardToDrawPile()
    {
        switch (Owner.PlayerRng.Transformations.NextInt(22))
        {
            case 0:
                await CardPileCmd.AddToCombatAndPreview<TheFool>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 1:
                await CardPileCmd.AddToCombatAndPreview<TheMagician>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 2:
                await CardPileCmd.AddToCombatAndPreview<TheHighPriestess>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 3:
                await CardPileCmd.AddToCombatAndPreview<TheEmpress>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 4:
                await CardPileCmd.AddToCombatAndPreview<TheEmperor>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 5:
                await CardPileCmd.AddToCombatAndPreview<TheHierophant>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 6:
                await CardPileCmd.AddToCombatAndPreview<TheLovers>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 7:
                await CardPileCmd.AddToCombatAndPreview<TheChariot>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 8:
                await CardPileCmd.AddToCombatAndPreview<Strength>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 9:
                await CardPileCmd.AddToCombatAndPreview<TheHermit>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 10:
                await CardPileCmd.AddToCombatAndPreview<WheelOfFortune>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 11:
                await CardPileCmd.AddToCombatAndPreview<Justice>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 12:
                await CardPileCmd.AddToCombatAndPreview<TheHangedMan>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 13:
                await CardPileCmd.AddToCombatAndPreview<Death>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 14:
                await CardPileCmd.AddToCombatAndPreview<Temperance>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 15:
                await CardPileCmd.AddToCombatAndPreview<TheDevil>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 16:
                await CardPileCmd.AddToCombatAndPreview<TheTower>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 17:
                await CardPileCmd.AddToCombatAndPreview<TheStar>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 18:
                await CardPileCmd.AddToCombatAndPreview<TheMoon>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 19:
                await CardPileCmd.AddToCombatAndPreview<TheSun>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 20:
                await CardPileCmd.AddToCombatAndPreview<Judgement>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            case 21:
                await CardPileCmd.AddToCombatAndPreview<TheWorld>(Owner.Creature, PileType.Draw, 1, Owner);
                break;
            
        }
    }
}