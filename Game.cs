using WL;
using WLO;
using WLO.Vector;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));
        
        Window.OnDestroy += window1 => {
            Logger.Info(window1 + " destroy)");
        };
        
        WindowClass test = new WindowClass("WOOWZLEGACY");
        Window window = new Window(test);
        
        Window window2 = new Window(WindowClass.Default_Button, new Window.WindowConstructor{
            Parent = window
        });

        window2.Size = new Vector2UI(200, 100);

        window2.Style = Native.Raw.Windows.BS_RADIOBUTTON;
        window2.Title = "test тестируйте)";
        Logger.Info(window2.Style);
        
        while(window.Alive){
            if(window.Alive){ window.Title = window.Position.ToPositionString() + " | " + window.Size.ToSizeString(); }

            Window.UpdateWindows();
        }
        
        return 0;
    }
}