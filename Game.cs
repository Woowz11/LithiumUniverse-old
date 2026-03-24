using WL;
using WLO;
using WLO.Vector;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));
        
        WLWindow window = new WLWindow(new WLWindow.Constructor());

        window.OnClose += _ => {
            return false;
        };
        
        while(window.Alive){
            WLWindow.UpdateWindows();
        }
        
        return 0;
    }
}