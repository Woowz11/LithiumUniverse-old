using WLO;
using WoowzEngine;
using Version = WLO.Version;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));
        
        Console.WriteLine(WL.Core.Metadata.Project);
        Console.WriteLine(WL.Core.Metadata.Engine );

        return 0;
    }
}