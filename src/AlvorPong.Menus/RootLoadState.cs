namespace AlvorPong;

/// <summary>Bootstraps the AlvorPong app scope, registers controls, and enters the main menu.</summary>
[Root]
public class RootLoadState(RootScripts scripts, RootState state, RootScope scope) : State
{
    public override void Load()
    {
        var app = scope.Scope<AppScope>();
        _ = app.Get<AppControls>();
        scripts.Add(app.Get<AppAudioScript>());
        state.Current = app.New<AppMenuState>();
    }
}
