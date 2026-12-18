namespace AlvorPong;

/// <summary>Defines all AlvorPong input contexts, 2-player routing, and rebindable actions.</summary>
[App]
public class AppControls
{
    private readonly InputContext matchContext;
    private readonly InputContext menuContext;
    private readonly AxisAction leftPaddle;
    private readonly AxisAction rightPaddle;
    private readonly DigitalAction pause;
    private readonly DigitalAction quickPlay;
    private readonly DigitalAction twoPlayers;
    private readonly DigitalAction back;

    /// <summary>Gets the gameplay context active during unpaused matches.</summary>
    public InputContext MatchContext => matchContext;

    /// <summary>Gets the menu shortcut context active on title, pause, and game-over screens.</summary>
    public InputContext MenuContext => menuContext;

    /// <summary>Gets Player 1 (left paddle) vertical movement axis (-1 up, +1 down).</summary>
    public AxisAction LeftPaddle => leftPaddle;

    /// <summary>Gets Player 2 (right paddle) vertical movement axis (-1 up, +1 down).</summary>
    public AxisAction RightPaddle => rightPaddle;

    /// <summary>Gets the pause toggle action during matches.</summary>
    public DigitalAction Pause => pause;

    /// <summary>Gets the quick-start / rematch shortcut on menus.</summary>
    public DigitalAction QuickPlay => quickPlay;

    /// <summary>Gets the two-player quick-start shortcut on the title screen.</summary>
    public DigitalAction TwoPlayers => twoPlayers;

    /// <summary>Gets the back / quit / resume shortcut on menus.</summary>
    public DigitalAction Back => back;

    public AppControls(RootInputActions actions)
    {
        actions.SetPlayerRouting(0, InputPlayerRouting.KeyboardAndGamepad(0));
        actions.SetPlayerRouting(1, InputPlayerRouting.KeyboardAndGamepad(1));

        matchContext = actions.DefineContext("Match", InputPriority.Gameplay, InputBlockPolicy.PassThrough, false);
        menuContext = actions.DefineContext("Menu", InputPriority.PauseMenu, InputBlockPolicy.PassThrough, false);

        leftPaddle = actions.DefineAxis(
                "Match",
                "LeftPaddle",
                "Left Paddle",
                "Match",
                0,
                InputActionOptions.DefaultAxis,
                InputBinding.Axis(Keys.W, Keys.S),
                InputBinding.Axis(GamepadButtons.DPadUp, GamepadButtons.DPadDown),
                InputBinding.GamepadAxis(GamepadAxis.LeftY))
            .WithLabels("up", "down");

        rightPaddle = actions.DefineAxis(
                "Match",
                "RightPaddle",
                "Right Paddle",
                "Match",
                1,
                InputActionOptions.DefaultAxis,
                InputBinding.Axis(Keys.I, Keys.K),
                InputBinding.Axis(Keys.Up, Keys.Down),
                InputBinding.Axis(GamepadButtons.DPadUp, GamepadButtons.DPadDown),
                InputBinding.GamepadAxis(GamepadAxis.LeftY))
            .WithLabels("up", "down");

        pause = actions.DefineDigital(
            "Match",
            "Pause",
            "Pause",
            InputBinding.Key(Keys.Escape),
            InputBinding.Gamepad(GamepadButtons.Start));

        quickPlay = actions.DefineDigital(
            "Menu",
            "QuickPlay",
            "Play vs AI / Rematch",
            InputBinding.Key(Keys.Enter),
            InputBinding.Key(Keys.KeypadEnter),
            InputBinding.Gamepad(GamepadButtons.A));

        twoPlayers = actions.DefineDigital(
            "Menu",
            "TwoPlayers",
            "Play Two Players",
            InputBinding.Key(Keys.T),
            InputBinding.Gamepad(GamepadButtons.Y));

        back = actions.DefineDigital(
            "Menu",
            "Back",
            "Back / Quit",
            InputBinding.Key(Keys.Escape),
            InputBinding.Gamepad(GamepadButtons.B));
    }
}
