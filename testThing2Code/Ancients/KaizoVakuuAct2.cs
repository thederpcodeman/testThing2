using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Runs;
using testThing2.testThing2Code.Relics;

namespace testThing2.testThing2Code.Ancients;

public class KaizoVakuuAct2 : CustomAncientModel {
    public override IEnumerable<EventOption> AllPossibleOptions
    {
        get => this.TotalPool();
    }
    protected override OptionPools MakeOptionPools => new OptionPools(
        [
            AncientOption<BloodSoakedRose>(),
            AncientOption<WhisperingEarring>(),
            AncientOption<Fiddle>()
        ], [
            AncientOption<PreservedFog>(),
            AncientOption<SereTalon>(),
            AncientOption<DistinguishedCape>()
        ], [
            AncientOption<ChoicesParadox>(),
            AncientOption<MusicBox>(),
            AncientOption<LordsParasol>(),
            AncientOption<JeweledMask>()
        ]
    );
    
    protected IEnumerable<EventOption> TotalPool()
    {
        List<EventOption> pool = new List<EventOption>();
        pool.Add(RelicOption<WhisperingEarring>());     // From Vakuu
        pool.Add(RelicOption<ToyBox>());                // From Tezcatara
        pool.Add(RelicOption<BiiigHug>());              // From Tezcatara
        pool.Add(RelicOption<CallingBell>());           // From Darv
        pool.Add(RelicOption<OcdRelic>());              // From Kaizo Vakuu
        pool.Add(RelicOption<FakeStoneHumidifier>());   // From Kaizo Vakuu
        pool.Add(RelicOption<OmegaStamp>());            // From Kaizo Vakuu
        pool.Add(RelicOption<CardedHeart>());           // From Kaizo Vakuu
        pool.Add(RelicOption<WardOfProtection>());      // From Kaizo Vakuu
        pool.Add(RelicOption<FlyingCarpetStrangler>()); // From Kaizo Vakuu
        pool.Add(RelicOption<ShatterRelic>());          // From Kaizo Vakuu
        pool.Add(RelicOption<BingBong>());              // From Events
        pool.Add(RelicOption<Circlet>());               // From Events
        pool.Add(RelicOption<FragrantMushroom>());      // From Events
        pool.Add(RelicOption<RoyalPoison>());           // From Events
        pool.Add(RelicOption<FakeSneckoEye>());         // From Events
        pool.Add(RelicOption<SneckoEye>());             // From Darv
        pool.Add(RelicOption<TeaOfDiscourtesy>());      // From Events
        pool.Add(RelicOption<Brimstone>());             // From Ironclad Shop Pool
        pool.Add(RelicOption<ObsidianCalendar>());      // From Kaizo Vakuu
        pool.Add(RelicOption<PaelsTooth>());            // From Pael
        pool.Add(RelicOption<GlupShitto>());            // From Kaizo Vakuu
        pool.Add(RelicOption<VoidVial>());              // From Kaizo Vakuu
        pool.Add(RelicOption<CursedBlade>());           // From Kaizo Vakuu
        pool.Add(RelicOption<UncountablyInfiniteBlades>());     // From Kaizo Vakuu
        pool.Add(RelicOption<BlackestOmen>());          // From Kaizo Vakuu
        pool.Add(RelicOption<VillainyRelicIronclad>()); // From Kaizo Vakuu
        pool.Add(RelicOption<VillainyRelicSilent>());   // From Kaizo Vakuu
        pool.Add(RelicOption<VillainyRelicRegent>());   // From Kaizo Vakuu
        pool.Add(RelicOption<VillainyRelicNecrobinder>()); // From Kaizo Vakuu
        pool.Add(RelicOption<VillainyRelicDefect>());   // From Kaizo Vakuu
        pool.Add(RelicOption<VillainyRelicFool>());   // From Kaizo Vakuu
        pool.Add(RelicOption<NeowsBones>());            // From Neow
        pool.Add(RelicOption<YourEternalRewardRelic>());// From Kaizo Vakuu
        pool.Add(RelicOption<SixSeven>());              // From Kaizo Vakuu
        pool.Add(RelicOption<Fanfiction>());            // From Kaizo Vakuu
        pool.Add(RelicOption<FunnyHat>());// From Kaizo Vakuu
        pool.Add(RelicOption<TheBlackBook>());
        pool.Add(RelicOption<TwinDice>());
        
        
        return pool;
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act.Index == 1;
    }
    
    public override bool ShouldForceSpawn(ActModel act, AncientEventModel? rngChosenAncient)
    {
        if (act.Index == 1 && ConfigurationThingy.forceKaizoVakuu)
        {
            return true;
        }
        return base.ShouldForceSpawn(act, rngChosenAncient);
    }

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        List<EventOption> offerings = new List<EventOption>();
        List<EventOption> finalOptions = new List<EventOption>();
        
        finalOptions.AddRange(MainPool());
        finalOptions.Add(VillainyPool());
        
        finalOptions.UnstableShuffle<EventOption>(this.Rng);
        if (Rng.NextInt(0, 10) == 0)
        {
            offerings.Add(finalOptions[0]);      
            offerings.Add(finalOptions[0]);
            offerings.Add(finalOptions[0]);
        }
        else
        {
            offerings.Add(finalOptions[0]);      
            offerings.Add(finalOptions[1]);
            offerings.Add(finalOptions[2]);
        }
        return offerings;
    }

    protected List<EventOption> MainPool()
    {
        List<EventOption> pool = new List<EventOption>();
        pool.Add(RelicOption<WhisperingEarring>());     // From Vakuu
        pool.Add(RelicOption<ToastyMittens>());         // From Tezcatara
        pool.Add(RelicOption<ToyBox>());                // From Tezcatara
        pool.Add(RelicOption<BiiigHug>());              // From Tezcatara
        pool.Add(RelicOption<CallingBell>());           // From Darv
        pool.Add(RelicOption<BiigHug>());               // From Kaizo Vakuu
        pool.Add(RelicOption<OcdRelic>());              // From Kaizo Vakuu
        pool.Add(RelicOption<FakeStoneHumidifier>());   // From Kaizo Vakuu
        pool.Add(RelicOption<OmegaStamp>());            // From Kaizo Vakuu
        pool.Add(RelicOption<CardedHeart>());            // From Kaizo Vakuu
        pool.Add(RelicOption<WardOfProtection>());            // From Kaizo Vakuu
        pool.Add(RelicOption<FlyingCarpetStrangler>()); // From Kaizo Vakuu
        pool.Add(RelicOption<ShatterRelic>());          // From Kaizo Vakuu
        pool.Add(RelicOption<BingBong>());              // From Events
        pool.Add(RelicOption<Circlet>());               // From Events
        pool.Add(RelicOption<FragrantMushroom>());      // From Events
        pool.Add(RelicOption<RoyalPoison>());           // From Events
        pool.Add(RelicOption<FakeSneckoEye>());         // From Events
        pool.Add(RelicOption<SneckoEye>());             // From Darv
        pool.Add(RelicOption<TeaOfDiscourtesy>());      // From Events
        pool.Add(RelicOption<Brimstone>());             // From Ironclad Shop Pool
        pool.Add(RelicOption<ObsidianCalendar>());      // From Kaizo Vakuu
        pool.Add(RelicOption<PaelsTooth>());            // From Pael
        pool.Add(RelicOption<GlupShitto>());            // From Kaizo Vakuu
        pool.Add(RelicOption<VoidVial>());              // From Kaizo Vakuu
        pool.Add(RelicOption<NeowsBones>());            // From Neow
        pool.Add(RelicOption<SixSeven>());              // From Kaizo Vakuu
        pool.Add(RelicOption<Fanfiction>());            // From Kaizo Vakuu
        pool.Add(RelicOption<TheBlackBook>());            // From Kaizo Vakuu
        pool.Add(RelicOption<TwinDice>());            // From Kaizo Vakuu
        
        pool.Add(RelicOption<CursedBlade>());           // From Kaizo Vakuu
        pool.Add(RelicOption<UncountablyInfiniteBlades>());     // From Kaizo Vakuu
        pool.Add(RelicOption<BlackestOmen>());          // From Kaizo Vakuu
        if (Owner.RunState.Players.Count > 1)
        {
            pool.Add(RelicOption<YourEternalRewardRelic>());// From Kaizo Vakuu
        }
        
        pool.Add(RelicOption<FunnyHat>());// From Kaizo Vakuu
        
        return pool;
    }
    protected EventOption VillainyPool()
    {
        List<EventOption> pool = new List<EventOption>();
    
        foreach (var player in Owner.RunState.Players)
        {
            if (player.Character is Ironclad)
            {
                pool.Add(RelicOption<VillainyRelicIronclad>()); // From Kaizo Vakuu
            } else if (player.Character is Silent)
            {
                pool.Add(RelicOption<VillainyRelicSilent>());   // From Kaizo Vakuu
            } else if (player.Character is Regent)
            {
                pool.Add(RelicOption<VillainyRelicRegent>());   // From Kaizo Vakuu
            } else if (player.Character is Necrobinder)
            {
                pool.Add(RelicOption<VillainyRelicNecrobinder>()); // From Kaizo Vakuu
            } else if (player.Character is Defect)
            {
                pool.Add(RelicOption<VillainyRelicDefect>());   // From Kaizo Vakuu
            } else if (player.Character is Fool)
            {
                pool.Add(RelicOption<VillainyRelicFool>());   // From Kaizo Vakuu
            }
        }
        
        pool.UnstableShuffle<EventOption>(this.Rng);
        
        
        
        return pool[0];
        
    }

    public override string? CustomScenePath => "scenes/events/background_scenes/testthingy-vakuuplusone.tscn";
    public override string? CustomMapIconPath => "testThing2/images/packed/map/ancient/ancient_node_testthingy2-vakuu_plus_one.png";

    public override string? CustomMapIconOutlinePath => "testThing2/images/packed/map/ancient/ancient_node_testthingy2-vakuu_plus_one_outline.png";

    public override string? CustomRunHistoryIconPath => "testThing2/images/ui/run_history/testhingy2-vakuu_plus_one.png";

    public override string? CustomRunHistoryIconOutlinePath => "testThing2/images/ui/run_history/testthingy2-vakuu_plus_one_outline.png";
    
    protected override async Task BeforeEventStarted(bool isPreFinished)
    {
        if (isPreFinished)
            return;
        Decimal amount = (Decimal) (Owner.Creature.MaxHp - Owner.Creature.CurrentHp);
        if (RunManager.Instance.HasAscension(AscensionLevel.WearyTraveler))
            amount *= 0.8M;
        await CreatureCmd.Heal(Owner.Creature, amount, false);
    }
    
}