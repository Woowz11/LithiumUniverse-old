using WLO;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));
        
        WLWindow window = new WLWindow(new WLWindow.Constructor());

        int i = 0;
        while(window.Alive){
            i++;
            window.Title = i.ToString();
            
            WLWindow.UpdateWindows();
        }
        
        return 0;
    }
}