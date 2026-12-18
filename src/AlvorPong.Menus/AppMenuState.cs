namespace AlvorPong;

/// <summary>Shows the main menu and starts matches from it.</summary>
[App]
public class AppMenuState(
    RootBackbuffer backbuffer,
    RootScreen screen,
    RootUi ui,
    AppAudio audio,
    AppControls controls,
    AppMainMenu menu,
    AppMatchStart matchStart,
    AppBlendUi bl) : State
{
    private EntMut menuNode;
    private InputContextLease menuLease;

    public override void Load()
    {
        menuLease = controls.MenuContext.Acquire();
        menuNode = Node(ui.Default.Root)
            .SizeRelativeV((1, 1));
        {
            menu.Create(menuNode);
        }
        screen.IsVisible = true;
    }

    public override void Unload()
    {
        menuLease.Dispose();
        NodesRemove(ui.Default.Root, menuNode);
        ui.Mouse.Release();
    }

    public override void Update(double delta)
    {
        if (!ui.Focus.IsKeyboardNavigation && controls.QuickPlay.WasPressed)
        {
            audio.Play(AppSound.MenuConfirm);
            matchStart.Run(new MatchConfig(RightIsAi: true));
            return;
        }

        if (controls.TwoPlayers.WasPressed)
        {
            audio.Play(AppSound.MenuConfirm);
            matchStart.Run(new MatchConfig(RightIsAi: false));
            return;
        }

        if (controls.Back.WasPressed || ui.Input.Cancel.WasPressed)
        {
            audio.Play(AppSound.MenuConfirm);
            screen.Close();
        }
    }

    public override void Render() => backbuffer.Clear(bl.S.Palette.AppBackground);
}
