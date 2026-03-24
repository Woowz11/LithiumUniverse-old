using WL;
using WLO;
using WLO.Vector;
using WoowzEngine;

namespace LithiumUniverse;

public static class Game{
    public static int Main(string[] Args){
        WE.Initialize(new ProjectMetadata("Lithium Universe", null, "Woowz11"));
        
        Window.OnDestroy += window1 => {
            Logger.Info(window1 + " <- DESTROYING");
        };
        
        WindowClass test = new WindowClass("WOOWZLEGACY");
        Window window = new Window(test);

        void create(string Class, Vector2I Position, Vector2UI Size){
            Window w = new Window(Class, new Window.WindowConstructor{
                Parent = window,
                Position = Position,
                Size = Size
            });
        }

        create(WindowClass.Default_Button, Vector2I.Zero, Vector2UI.One * 100);
        create(WindowClass.Default_Button, new Vector2I(100, 0), Vector2UI.One * 100);
        create(WindowClass.Default_Button, new Vector2I(0, 100), Vector2UI.One * 100);
        create(WindowClass.Default_Button, new Vector2I(100, 100), Vector2UI.One * 100);
        
        Logger.Info(window);
        
        while(window.Alive){
            if(window.Alive){ window.Title = window.Position.ToPositionString() + " | " + window.Size.ToSizeString(); }

            Window.UpdateWindows();
        }
        
        return 0;
    }
}