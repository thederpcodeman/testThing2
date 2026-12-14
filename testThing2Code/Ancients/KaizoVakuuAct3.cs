using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using testThing2.testThing2Code.Relics;

namespace testThing2.testThing2Code.Ancients;

public class KaizoVakuuAct3 : CustomAncientModel {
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
        pool.Add(RelicOption<BiiigHug>());              // From Tezcatara
        pool.Add(RelicOption<CallingBell>());           // From Darv
        pool.Add(RelicOption<BiigHug>());               // From Kaizo Vakuu
        pool.Add(RelicOption<FakeStoneHumidifier>());   // From Kaizo Vakuu
        pool.Add(RelicOption<WardOfProtection>());            // From Kaizo Vakuu
        pool.Add(RelicOption<BottomlessBox>());            // From Kaizo Vakuu
        pool.Add(RelicOption<FlyingCarpetStrangler>()); // From Kaizo Vakuu
        pool.Add(RelicOption<Reject>());                // From Kaizo Vakuu
        pool.Add(RelicOption<BingBong>());              // From Events
        pool.Add(RelicOption<Circlet>());               // From Events
        pool.Add(RelicOption<FragrantMushroom>());      // From Events
        pool.Add(RelicOption<RoyalPoison>());           // From Events
        pool.Add(RelicOption<FakeSneckoEye>());         // From Events
        pool.Add(RelicOption<TeaOfDiscourtesy>());      // From Events
        pool.Add(RelicOption<Brimstone>());             // From Ironclad Shop Pool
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
        pool.Add(RelicOption<YourEternalRewardRelic>());// From Kaizo Vakuu
        pool.Add(RelicOption<SixSeven>());              // From Kaizo Vakuu
        pool.Add(RelicOption<Fanfiction>());            // From Kaizo Vakuu
        pool.Add(RelicOption<Pokotho>()); // Pokotho
        pool.Add(RelicOption<Bliklotep>()); // Bliklotep
        pool.Add(RelicOption<TnoyKaraxis>()); //T'noy Karaxis
        pool.Add(RelicOption<Nibblenephim>()); // Nibblenephim
        pool.Add(RelicOption<WaggogYwrath>()); //T Waggog Y'wrath
        pool.Add(RelicOption<FunnyHat>());// From Kaizo Vakuu
        
        return pool;
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act.Index == 2;
    }
    
    public override bool ShouldForceSpawn(ActModel act, AncientEventModel? rngChosenAncient)
    {
        if (act.Index == 2 && ConfigurationThingy.forceKaizoVakuu)
        {
            return true;
        }
        return base.ShouldForceSpawn(act, rngChosenAncient);
    }

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        if (Owner.GetRelic<TheBlackBook>() != null)
        {
            return BlackAndWhitePool();
        }
        
        List<EventOption> offerings = new List<EventOption>();
        List<EventOption> finalOptions = new List<EventOption>();
        
        finalOptions.AddRange(MainPool());
        finalOptions.Add(VillainyPool());
        
        finalOptions.UnstableShuffle<EventOption>(this.Rng);
        if (Rng.NextInt(0, 12) == 0)
        {
            offerings.Add(finalOptions[0]);      
            offerings.Add(finalOptions[0]);
            offerings.Add(finalOptions[0]);
        }
        else
        {
            offerings.Add(finalOptions[0]);      
            offerings.Add(finalOptions[1]);
            offerings.Add(RelicOption<Reject>());
        }
        return offerings;
    }

    protected List<EventOption> MainPool()
    {
        List<EventOption> pool = new List<EventOption>();
        pool.Add(RelicOption<BiiigHug>());              // From Tezcatara
        pool.Add(RelicOption<CallingBell>());           // From Darv
        pool.Add(RelicOption<BiigHug>());               // From Kaizo Vakuu
        pool.Add(RelicOption<FakeStoneHumidifier>());   // From Kaizo Vakuu
        pool.Add(RelicOption<WardOfProtection>());      // From Kaizo Vakuu
        pool.Add(RelicOption<BottomlessBox>());            // From Kaizo Vakuu
        pool.Add(RelicOption<FlyingCarpetStrangler>());            // From Kaizo Vakuu
        pool.Add(RelicOption<BingBong>());              // From Events
        pool.Add(RelicOption<Circlet>());               // From Events
        pool.Add(RelicOption<FragrantMushroom>());      // From Events
        pool.Add(RelicOption<RoyalPoison>());           // From Events
        pool.Add(RelicOption<FakeSneckoEye>());         // From Events
        pool.Add(RelicOption<TeaOfDiscourtesy>());      // From Events
        pool.Add(RelicOption<Brimstone>());             // From Ironclad Shop Pool
        pool.Add(RelicOption<PaelsTooth>());            // From Pael
        pool.Add(RelicOption<GlupShitto>());            // From Kaizo Vakuu
        pool.Add(RelicOption<VoidVial>());              // From Kaizo Vakuu
        pool.Add(RelicOption<SixSeven>());              // From Kaizo Vakuu
        pool.Add(RelicOption<Fanfiction>());            // From Kaizo Vakuu
        
        
        if (Owner != null)
        {
            List<EventOption> LiB = BlackAndWhitePool().ToList<EventOption>();
            pool.Add(LiB[Owner.PlayerRng.NonCombatGeneration.NextInt(0, LiB.Count)]);
        }
        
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

    protected IReadOnlyList<EventOption> BlackAndWhitePool()
    {
        List<EventOption> offerings = new List<EventOption>();
        
        offerings.Add(RelicOption<Pokotho>()); // Pokotho
        offerings.Add(RelicOption<Bliklotep>()); // Bliklotep
        offerings.Add(RelicOption<TnoyKaraxis>()); // T'noy Karaxis
        offerings.Add(RelicOption<Nibblenephim>()); // Nibblenephim
        offerings.Add(RelicOption<WaggogYwrath>()); // Waggog Y'wrath
        
        return offerings;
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