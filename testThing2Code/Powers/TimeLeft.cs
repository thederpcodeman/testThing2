using MegaCrit.Sts2.Core.Entities.Powers;
using testThing2.testThing2Code.Powers;

namespace testThing2.testThing2Code.Powers;

public class TimeLeft() : testThing2Power
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    
}