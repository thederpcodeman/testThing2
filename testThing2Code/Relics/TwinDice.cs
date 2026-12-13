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
        "Twin Dice",
        "Roll the Golden Die for a boon and the Cursed Die for a bane each turn.",
        "Roll the Golden Die for a boon and the Cursed Die for a bane each turn.");
    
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
                break;
            case 2:
                Flash();
                await PowerCmd.Apply<Gold2>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 3:
                Flash();
                await PowerCmd.Apply<Gold3>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 4:
                Flash();
                await PowerCmd.Apply<Gold4>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 5:
                Flash();
                await PowerCmd.Apply<Gold5>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 6:
                Flash();
                await PowerCmd.Apply<Gold6>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 7:
                Flash();
                await PowerCmd.Apply<Gold7>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 8:
                Flash();
                await PowerCmd.Apply<Gold8>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 9:
                Flash();
                await PowerCmd.Apply<Gold9>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 10:
                Flash();
                await PowerCmd.Apply<Gold10>(choiceContext, Owner.Creature, 1M, null, null);
                break;
        }
        
        switch (cursedRoll)
        {
            case 1:
                Flash();
                await PowerCmd.Apply<Cursed1>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 2:
                Flash();
                await PowerCmd.Apply<Cursed2>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 3:
                Flash();
                await PowerCmd.Apply<Cursed3>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 4:
                Flash();
                await PowerCmd.Apply<Cursed4>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 5:
                Flash();
                await PowerCmd.Apply<Cursed5>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 6:
                Flash();
                await PowerCmd.Apply<Cursed6>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 7:
                Flash();
                await PowerCmd.Apply<Cursed7>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 8:
                Flash();
                await PowerCmd.Apply<Cursed8>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 9:
                Flash();
                await PowerCmd.Apply<Cursed9>(choiceContext, Owner.Creature, 1M, null, null);
                break;
            case 10:
                Flash();
                await PowerCmd.Apply<Cursed10>(choiceContext, Owner.Creature, 1M, null, null);
                break;
        }
    }
}