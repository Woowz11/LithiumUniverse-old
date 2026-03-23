using WL;
using WLO;
using WLO.Vector;
using WoowzEngine;

namespace LithiumUniverse;

/// <summary>
/// ОШИБКИ?
/// два раза вызывается завершение работы? если завершить через консоль
/// </summary>

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));

        WindowClass test = new WindowClass("WOOWZLEGACY");
        
        Window window = new Window(test);
        Window.OnDestroy += window1 => {
            Logger.Info(" destroy)");
        };

        window.Position = new Vector2I(100, 100);
        window.Size = new Vector2UI(250, 250);

        window.OnVisible += (window1, b) => {
            Logger.Info("test " + b);
        };
        
        while(window.Alive){
            window.Title = window.Position.ToPositionString() + " | " + window.Size.ToSizeString();

            Window.UpdateWindows();
        }
        
        return 0;
    }
}