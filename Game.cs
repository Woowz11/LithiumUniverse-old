using WL;
using WLO;
using WLO.Vector;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));
        
        Window.OnGlobalDestroy += window1 => {
            Logger.Info(window1 + " <- GLOBAL DESTROYING");
        };

        WLWindow window = new WLWindow(new WLWindow.Constructor());
        window.OnDestroy += _ => {
            Logger.Info(_ + " <- WL DESTROYING");
        };

        window.Original.OnDestroy += _ => {
            Logger.Info(_ + " <- DESTROYING");
        };
        
        while(window.Alive){

            WLWindow.UpdateWindows();
        }
        
        return 0;
    }
}